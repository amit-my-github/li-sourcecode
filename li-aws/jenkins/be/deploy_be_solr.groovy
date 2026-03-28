#!groovy

pipeline {
  agent any
  //
  // mandatory parameters
  //
  parameters {
    choice(choices: ["tst", "acc", "prd"], description: 'Deploy Environment', name: 'be_environment')
    booleanParam(defaultValue: false, description: 'Force the deployment of collections.', name: 'force_collections')
    booleanParam(defaultValue: false, description: 'Force a restart of Solr.', name: 'force_restart')
    booleanParam(defaultValue: false, description: 'Force upload of Solr.xml', name: 'force_upload_solr_xml')
    string(defaultValue: "test", description: 'LI-AWS Branch', name: 'aws_branch')
    booleanParam(defaultValue: false, description: 'Run Ansible with --check to dry-run deployment.', name: 'ansible_check_mode')
    // force_upload_solr_xml
  }
  //
  // stages
  //
  stages {

    stage('Input_Verification') {
      steps {
        println("About to deploy with:")
        println("be_environment - '${params.be_environment}'")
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
        //
        // get ssh credentials from Jenkins keystore
        //
        sshagent(credentials : ['li-aws-' + params.be_environment]) {
          script {
            //
            // some needed variables
            //
            env.webhook_deployment = 'https://wolterskluwer.webhook.office.com/webhookb2/4422fbb4-0b8f-4721-804f-61507c9e7672@8ac76c91-e7f1-41ff-a89c-3553b2da2c17/IncomingWebhook/fe3ae5af9f4142b894f3f6e10c3572d0/4f8102db-6152-41f0-bd95-5bedd07d37ab'
            env.webhook_timeline = 'https://wolterskluwer.webhook.office.com/webhookb2/4422fbb4-0b8f-4721-804f-61507c9e7672@8ac76c91-e7f1-41ff-a89c-3553b2da2c17/IncomingWebhook/cb50eb014939423fa3054805e63326db/4f8102db-6152-41f0-bd95-5bedd07d37ab'
            env.bastion_host = 'ec2-user@bastion.' + params.be_environment + '.legalintelligence.com'
            env.build_user = currentBuild.getBuildCauses('hudson.model.Cause$UserIdCause')['userId']
            //
            // check for Ansible --check mode
            //
            env.ansible_check_mode = ''
            if ( params.ansible_check_mode == true ) {
              env.ansible_check_mode = '--check'
            }
            //
            // check for solr restart
            //
            env.force_restart = ''
            if ( params.force_restart == true ) {
              env.force_restart = '-e force_restart=true'
            }
            //
            // check for solr restart
            //
            env.force_upload_solr_xml = '-e force_upload_solr_xml=false'
            if ( params.force_upload_solr_xml == true ) {
              env.force_upload_solr_xml = '-e force_upload_solr_xml=true'
            }
            //
            // Create MS Teams message
            // Only send MS Teams message when not using check_mode
            //
            if ( env.ansible_check_mode == '' ) {
              office365ConnectorSend webhookUrl: env.webhook_deployment,
              message: '## Solr Deployment AWS ' + params.be_environment.toUpperCase() + ' from branch: ' + params.aws_branch,
              status: '**Started**'
            }
          }
          //
          // login with ssh to bastion host and start Ansible playbook
          //
          sh "ssh -o StrictHostKeyChecking=no ${env.bastion_host} -C 'cd /data/aws && git checkout --force master && git pull && git checkout ${params.aws_branch} && git pull && ansible-playbook /data/aws/ansible/deploy_be_solr.yml -e build_user=${env.build_user} -e build_revision=${params.aws_branch} ${env.ansible_check_mode} ${env.force_restart} ${env.force_upload_solr_xml} -e force_collections=${params.force_collections}'"
        }
      }
    }
  }

  post {
    failure {
        // Only send MS Teams message when not using check_mode
        script {
          if ( env.ansible_check_mode == '' ) {
            office365ConnectorSend webhookUrl: 'https://wolterskluwer.webhook.office.com/webhookb2/4422fbb4-0b8f-4721-804f-61507c9e7672@8ac76c91-e7f1-41ff-a89c-3553b2da2c17/IncomingWebhook/fe3ae5af9f4142b894f3f6e10c3572d0/4f8102db-6152-41f0-bd95-5bedd07d37ab',
            message: '## Solr Deployment AWS ' + params.be_environment.toUpperCase() + ' from branch: ' + params.aws_branch,
            status: '**Failed.**'
          }
        }
    }
    success {
        // Only send MS Teams message when not using check_mode
        script {
          if ( env.ansible_check_mode == '' ) {
            office365ConnectorSend webhookUrl: 'https://wolterskluwer.webhook.office.com/webhookb2/4422fbb4-0b8f-4721-804f-61507c9e7672@8ac76c91-e7f1-41ff-a89c-3553b2da2c17/IncomingWebhook/cb50eb014939423fa3054805e63326db/4f8102db-6152-41f0-bd95-5bedd07d37ab',
            message: '## Solr Deployment AWS ' + params.be_environment.toUpperCase() + ' from branch: ' + params.aws_branch,
            status: '**Successful**'
          }
        }
    }
  }

}
