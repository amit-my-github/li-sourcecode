#!groovy

pipeline {
  agent any
  //
  // mandatory parameters
  //
  parameters {
        choice(choices: ['tst', 'acc', 'prd'], description: 'Deploy Environment', name: 'fe_environment')
        string(defaultValue: 'test', description: 'li-aws branch', name: 'aws_branch')
        string(defaultValue: 'test', description: 'li-wordpress branch', name: 'wp_branch')
        booleanParam(defaultValue: false, description: 'Run Ansible with --check to dry-run deployment.', name: 'ansible_check_mode')
  }
  //
  // stages
  //
  stages {
    stage('deployment') {
      steps {
        //
        // get ssh credentials from Jenkins keystore
        //
        sshagent(credentials : ['li-aws-' + params.fe_environment]) {
          script {
            //
            // some needed variables
            //
            env.webhook_deployment = 'https://wolterskluwer.webhook.office.com/webhookb2/4422fbb4-0b8f-4721-804f-61507c9e7672@8ac76c91-e7f1-41ff-a89c-3553b2da2c17/IncomingWebhook/fe3ae5af9f4142b894f3f6e10c3572d0/4f8102db-6152-41f0-bd95-5bedd07d37ab'
            env.webhook_timeline = 'https://wolterskluwer.webhook.office.com/webhookb2/4422fbb4-0b8f-4721-804f-61507c9e7672@8ac76c91-e7f1-41ff-a89c-3553b2da2c17/IncomingWebhook/cb50eb014939423fa3054805e63326db/4f8102db-6152-41f0-bd95-5bedd07d37ab'
            env.bastion_host = 'ec2-user@bastion.' + params.fe_environment + '.legalintelligence.com'
            env.build_user = currentBuild.getBuildCauses('hudson.model.Cause$UserIdCause')['userId']
            //
            // check for Ansible --check mode
            //
            env.ansible_check_mode = ''
            if ( params.ansible_check_mode == true ) {
              env.ansible_check_mode = '--check'
            }
            //
            // create MS Teams message
            // Only send MS Teams message when not using check_mode
            //
            if ( env.ansible_check_mode == '' ) {
              office365ConnectorSend webhookUrl: env.webhook_deployment,
              message: '## FE CMS Deployment ',
              status: '**Started**'
            }
          }
          //
          // login with ssh to bastion host and start Ansible playbook
          //
          sh "ssh -o StrictHostKeyChecking=no ${env.bastion_host} -C 'cd /data/aws && git checkout --force \'${params.aws_branch}\' && git pull && ansible-playbook /data/aws/ansible/deploy_wordpress.yml ${env.ansible_check_mode}' -e build_user=${env.build_user} -e wp_branch=${params.wp_branch}"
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
          message: '## FE CMS Deployment ' + params.fe_version_dir + ' | ' + params.fe_version,
          status: '**Failed.**'
        }
      }
    }

    success {
      // Only send MS Teams message when not using check_mode
      script {
        if ( env.ansible_check_mode == '' ) {
          office365ConnectorSend webhookUrl: env.webhook_timeline,
          message: '## FE CMS Deployment ' + params.fe_version_dir + ' | ' + params.fe_version,
          status: '**Successful**'
        }
      }
    }
  }
}
