#!groovy

pipeline {
  agent any

  parameters {
    choice(choices: ["backend", "solr"], description: 'Service to restart', name: 'be_service')
    choice(choices: ["all", "idx-t01", "idx-t02", "vw"], description: 'Limit restarts for BE to VW/IDX default ALL', name: 'be_server_limit')
    booleanParam(defaultValue: false, description: 'Run Ansible with --check to dry-run deployment.', name: 'ansible_check_mode')
  }

  stages {
    stage('restart') {

      steps {

        sshagent(credentials : ['li-aws-tst']) {
          script {
            // needed variables
            env.webhook_deployment = 'https://wolterskluwer.webhook.office.com/webhookb2/4422fbb4-0b8f-4721-804f-61507c9e7672@8ac76c91-e7f1-41ff-a89c-3553b2da2c17/IncomingWebhook/fe3ae5af9f4142b894f3f6e10c3572d0/4f8102db-6152-41f0-bd95-5bedd07d37ab'
            env.webhook_timeline = 'https://wolterskluwer.webhook.office.com/webhookb2/4422fbb4-0b8f-4721-804f-61507c9e7672@8ac76c91-e7f1-41ff-a89c-3553b2da2c17/IncomingWebhook/cb50eb014939423fa3054805e63326db/4f8102db-6152-41f0-bd95-5bedd07d37ab'
            // variables for playbook
            env.bastion_host = 'ec2-user@bastion.tst.legalintelligence.com'
            env.be_tag = params.be_service
            env.be_service = "solr"
            if (params.be_service == 'backend') {
              env.be_tag = 'cm'
              env.be_service = params.be_service
            }
            // Anisble check mode
            env.ansible_check_mode = ''
            if ( params.ansible_check_mode == true ) {
              env.ansible_check_mode = '--check'
            }
            //
            // limit restart to these BE servers
            //
            env.server_limit = ''
            if (params.be_server_limit == 'vw') {
              env.server_limit = '--limit=AIENETSTLIVWR01'
            } 
            else if (params.be_server_limit == 'idx-t01') {
              env.server_limit = '--limit=AIENETSTLIIDX01'
            }
            else if (params.be_server_limit == 'idx-t02') {
              env.server_limit = '--limit=AIENETSTLIIDX02'
            }
          }
          // execute the playbook
          sh "ssh -o StrictHostKeyChecking=no ${env.bastion_host} -C 'cd /data/aws && ansible-playbook /data/aws/ansible/be_restarts.yml -e be_service=${env.be_service} -e be_tag=${env.be_tag} ${env.server_limit} ${env.ansible_check_mode}'"
        }
      }
    }
  }

  post {
    failure {
        office365ConnectorSend webhookUrl: env.webhook_timeline,
        message: '## Restart of ' + params.be_service.toUpperCase() + ' servers on TST',
        status: '**Failed.**'
    }
    success {
        office365ConnectorSend webhookUrl: env.webhook_timeline,
        message: '## Restart of ' + params.be_service.toUpperCase() + ' servers on TST',
        status: '**Successful**'
    }
  }
}
