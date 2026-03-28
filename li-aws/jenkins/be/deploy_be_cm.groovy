#!groovy

pipeline {
  agent any
  //
  // mandatory parameters
  //
  parameters {
        string(defaultValue: "LATEST", description: 'Deploy version', name: 'be_version')
        string(defaultValue: "test", description: 'LI-AWS Branch', name: 'aws_branch')
        choice(choices: ["idx-t01", "idx-t02", "vw", "all"], description: 'Limit deployment to VW/IDX default IDX', name: 'server_limit')
        booleanParam(defaultValue: false, description: 'Force Deployment.', name: 'force_backend_deployment')
        booleanParam(defaultValue: false, description: 'Run Ansible with --check to dry-run deployment.', name: 'ansible_check_mode')
  }
  //
  // stages
  //
  stages {

    stage('Input_Verification') {
      steps {
        println("About to deploy with:")
        println("be_version - '${params.be_version}'")
        println("aws_branch - '${params.aws_branch}'")

        script {
          if (params.aws_branch == "") {
            error("LI-AWS Branch parameter not set on the build options before clicking the build button.")
          }
        }
      }
    }

    stage('deployment') {
      steps {
        sshagent(credentials : ['li-aws-tst']) {
          script {
            //
            // some needed variables
            //
            env.webhook_deployment = 'https://wolterskluwer.webhook.office.com/webhookb2/4422fbb4-0b8f-4721-804f-61507c9e7672@8ac76c91-e7f1-41ff-a89c-3553b2da2c17/IncomingWebhook/fe3ae5af9f4142b894f3f6e10c3572d0/4f8102db-6152-41f0-bd95-5bedd07d37ab'
            env.webhook_timeline = 'https://wolterskluwer.webhook.office.com/webhookb2/4422fbb4-0b8f-4721-804f-61507c9e7672@8ac76c91-e7f1-41ff-a89c-3553b2da2c17/IncomingWebhook/cb50eb014939423fa3054805e63326db/4f8102db-6152-41f0-bd95-5bedd07d37ab'
            env.bastion_host = 'ec2-user@bastion.tst.legalintelligence.com'
            //
            // check for Ansible --check mode
            //
            env.ansible_check_mode = ''
            if ( params.ansible_check_mode == true ) {
              env.ansible_check_mode = '--check'
            }
            //
            // Force Deployment
            //
            env.force_backend_deployment = ''
            if ( params.force_backend_deployment == true ) {
              env.force_backend_deployment = '-e force_backend_deployment=True'
            }
            //
            // limit deployment to these servers
            //
            env.server_limit = ''
            if (params.server_limit == 'vw') {
              env.server_limit = '--limit=tag_be_cm_vw_node_t01'
            } else if (params.server_limit == 'idx-t01') {
              env.server_limit = '--limit=tag_be_cm_idx_node_t01'
            } else if (params.server_limit == 'idx-t02') {
              env.server_limit = '--limit=tag_be_cm_idx_node_t02'
            }
            //
            // create MS Teams message
            // Only send MS Teams message when not using check_mode
            //
            JOB_STARTED_BY = "${currentBuild.getBuildCauses()[0].shortDescription}"
            if ( env.ansible_check_mode == '' ) {
              office365ConnectorSend webhookUrl: env.webhook_deployment,
              message: "```## Backend Deployment TST\nli-aws branch: ${params.aws_branch}\nversion     : ${params.be_version}\nstarted by   : ${JOB_STARTED_BY}"
              status: '**Started**'
            }
          }
          //
          // login with ssh to bastion host and start Ansible playbook
          //
          sh "ssh -o StrictHostKeyChecking=no ${env.bastion_host} -C 'cd /data/aws && git checkout --force master && git pull && git checkout ${params.aws_branch} && git pull && ansible-playbook /data/aws/ansible/deploy_be_cm.yml -e aws_branch=${params.aws_branch} -e backend_version=${params.be_version} ${env.server_limit} ${env.ansible_check_mode} ${env.force_backend_deployment}'"
        }
      }
    }
  }

  post {
    failure {
      // Only send MS Teams message when not using check_mode
        script {
          if ( env.ansible_check_mode == '' ) {
            office365ConnectorSend webhookUrl: env.webhook_deployment,
            message: '## Backend Deployment TST from branch: ' + params.aws_branch + ' and version: ' + params.be_version,
            status: '**Failed.**'
          }
        }
      } // end failure
    success {
      // Only send MS Teams message when not using check_mode
      script {
        if ( env.ansible_check_mode == '' ) {
          office365ConnectorSend webhookUrl: env.webhook_timeline,
          message: '## Backend Deployment TST from branch: ' + params.aws_branch + ' and version: ' + params.be_version,
          status: '**Successful**'
        }
      }
    } // end success
  } // end post
} // end pipeline
