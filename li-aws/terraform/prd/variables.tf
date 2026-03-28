# PRODUCTION
variable "env" {

  default = {

    vpc_id              = "vpc-049e7f90f69be69fc"
    region              = "eu-west-1"
    domain_name_servers = ["AmazonProvidedDNS"]
    ntp_servers         = ["169.254.169.123"]

    availability_zones = ["eu-west-1a", "eu-west-1b", "eu-west-1a"]

    zone_ids = {
      public  = "Z00257773GL9PJD0AIAYU"
      private = "Z055613611Z4JPGHOMSI0"
    }
    # ALB CONFIG
    alb = {
      enable_http2 = true
      # ssl_policy   = "ELBSecurityPolicy-FS-1-2-Res-2019-08"
      ssl_policy = "ELBSecurityPolicy-TLS-1-2-Ext-2018-06"
    }
    alb_int = {
      enable_http2 = true
      # ssl_policy   = "ELBSecurityPolicy-FS-1-2-Res-2019-08"
      ssl_policy = "ELBSecurityPolicy-TLS-1-2-Ext-2018-06"
    }
    #
    # GBS SECURITY GROUPS
    gbs_security_groups = {
      bke = ["AIENE-D005-B255-NSG-PRD1-BKE1", "AIRW1-LNR-Prod1-NSG-BE1"]
      cre = ["AIENE-D005-B255-NSG-PRD1-CRE1", "AIRW1-LNR-Prod1-NSG-CORE1"]
      dmz = ["AIENE-D005-B255-NSG-PRD1-DMZ1", "AIRW1-LNR-Prod1-NSG-DMZ1"]
      edg = ["AIENE-D005-B255-NSG-PRD1-EDG1", "AIRW1-LNR-Prod1-NSG-EDGE1"]
    }
    #
    # SUBNETS
    subnets = {
      bke = ["subnet-0a576c5656f1ddbfa", "subnet-0e623b9d73800b998", "subnet-0a576c5656f1ddbfa"]
      cre = ["subnet-02fff403ed379487e", "subnet-09b5b8a62d8d1df0c", "subnet-02fff403ed379487e"]
      dmz = ["subnet-0a837754a35bc0529", "subnet-0bcef12950c38b69c", "subnet-0a837754a35bc0529"]
      edg = ["subnet-0a04c99a4732d3ec4", "subnet-0fbebc66248c4d5cf", "subnet-0a04c99a4732d3ec4"]
    }

    cidr_blocks = {
      # VPC
      bke = ["10.117.13.128/27", "10.117.13.192/27"],
      dmz = ["10.117.12.128/27", "10.117.12.192/27"],
      cre = ["10.117.12.0/26", "10.117.12.64/26"],
      edg = ["10.117.13.0/27", "10.117.13.64/27"],
      # PRD OPEN TO THE WORLD
      allowed = ["0.0.0.0/0"],
      # NEW RELIC
      new_relic = [""],
      # GBS ALLOWED LIST (NEEDS WORK!)
      gbs_allowed = [
        "10.10.12.0/23",    # L&R VPN
        "10.10.10.0/23",    # L&R VPN
        "10.230.64.214/32", # Manish Solanski, Gateway
        "10.230.65.92/32",  # Bhavnik, Gateway
        "10.230.66.117/32", # Jaimin Patel, Gateway
        "10.230.70.108/32", # Amit Gupta, Gateway
        # "10.235.200.168/32", # Reddy, Ramesh AWS Workspace
        "10.230.71.45/32",   # Levon Aloyan AWS WorkSpace
        "10.235.205.20/32",  # Tigran Gyozalyan  Workspace
        "10.235.219.64/32",  # Hayk Aloyan AWS Workspace
        "10.246.17.178/32",  # Abhay Wadnere 
        "10.230.68.121/32",  # Gagik Sargyan
        "10.235.205.72/32",  # Varduhi Karapetyan
        "10.230.65.211/32",  # Avdalyan, Sergey 
        "10.236.4.152/32",   # GBS GRAFANA MONITORING
        "10.236.4.220/32",   # GBS JUMP STATION (Pietro Fiore)
        "10.39.48.0/21",     # IPM Vodafone-VPN-FortiToken
        "10.39.148.0/23",    # IPM VPN CISCO datacenter
        "10.39.56.0/22",     # IPM VPN_anyc-DUO_ASA
        "10.39.142.0/24",    # IPM VPN CISCO datacenter
        "10.235.194.137/32", # SIEM TEAM Gupta, Komal Krishnaprasad
        "10.39.127.0/24",    # CYBERARK  
        "10.242.6.132/32",   # CYBERARK 
        "10.242.6.133/32",   # CYBERARK 
        "10.242.7.136/32",   # CYBERARK 
        "10.242.7.134/32",   # CYBERARK 
        "10.242.6.138/32",   # CYBERARK 
        "10.242.6.139/32",   # CYBERARK 
        "10.242.7.132/32",   # CYBERARK 
        "10.242.7.133/32",   # CYBERARK 
        "10.242.6.70/32",    # CYBERARK 
      ],
      cyber_ark = [
        "10.39.127.0/24",  # CYBERARK  
        "10.242.6.132/32", # CYBERARK 
        "10.242.6.133/32", # CYBERARK 
        "10.242.7.136/32", # CYBERARK 
        "10.242.7.134/32", # CYBERARK 
        "10.242.6.138/32", # CYBERARK 
        "10.242.6.139/32", # CYBERARK 
        "10.242.7.132/32", # CYBERARK 
        "10.242.7.133/32", # CYBERARK 
        "10.242.6.70/32",  # CYBERARK 
      ],
      # ONEID TEAM
      external = [
        "10.230.71.216/32", # AWS WORKSPACE Silin Uladzislau
        "10.230.66.11/32",  # DANIEL FAZEKAS
        "10.230.67.115/32", # ISTVAN BAROTI
        "10.230.66.156/32", # ARTUR SAFRANY
      ]
      # ALLOW EIPS
      eips = [
        "52.19.100.99/32",
        "54.220.164.147/32"
      ]
    }

    domains = {
      api               = "api.legalintelligence.com"
      files             = "files.legalintelligence.com"
      files_int         = "files.prd.legalintelligence.com"
      ping_federate     = "pf.prd.legalintelligence.com"
      ping_federate_app = "pf-admin.prd.legalintelligence.com"
      private           = "int.prd"
      public            = "prd.legalintelligence.com"
      web               = "web.prd.legalintelligence.com"
      www               = "www.legalintelligence.com"
    }

    names = {
      single = "p"
      short  = "prd"
      full   = "production"
      name   = "LI_PRD"
    }
    #
    # DATABASES
    databases = {

      fe_ui_db = {
        allocated_storage          = 1000
        max_allocated_storage      = 0
        apply_immediately          = true
        auto_minor_version_upgrade = false
        backup_retention_period    = 35
        deletion_protection        = true
        engine                     = "sqlserver-se"
        engine_version             = "15.00.4073.23.v1"
        identifier                 = "aieneprdlimsrds"
        instance_class             = "db.m5.2xlarge"
        license_model              = "license-included"
        maintenance_window         = "tue:03:51-tue:04:21"
        major_engine_version       = "15.00"
        multi_az                   = true
        name                       = "aieneprdlimsrds"
        publicly_accessible        = false
        skip_final_snapshot        = true
        storage_encrypted          = true
        storage_type               = "gp2"

        subnet = {
          name = "db_sn_li_prd"
        }
      }

      db_wordpress = {
        allocated_storage          = 100
        apply_immediately          = true
        auto_minor_version_upgrade = true
        backup_retention_period    = 35
        deletion_protection        = true
        engine                     = "mysql"
        engine_version             = "5.7.38"
        family                     = "mysql5.7"
        identifier                 = "aieneprdlimyrds-wp"
        instance_class             = "db.t2.small"
        maintenance_window         = "tue:03:51-tue:04:21"
        multi_az                   = false
        name                       = "aieneprdlimyrds-wp"
        parameter_group_name       = "db-pg-mysql-wp"
        publicly_accessible        = false
        skip_final_snapshot        = true
        storage_encrypted          = true
        storage_type               = "gp2"

        subnet = {
          name = "db_sn_wordpress"
        }
      }

      db_owncloud = {
        allocated_storage          = 100
        apply_immediately          = true
        auto_minor_version_upgrade = true
        backup_retention_period    = 35
        deletion_protection        = true
        engine                     = "mysql"
        engine_version             = "5.7.38"
        family                     = "mysql5.7"
        identifier                 = "aieneprdlimyrds-oc"
        instance_class             = "db.t2.small"
        maintenance_window         = "tue:03:51-tue:04:21"
        multi_az                   = false
        name                       = "aieneprdlimyrds-oc"
        parameter_group_name       = "db-pg-mysql-oc"
        publicly_accessible        = false
        skip_final_snapshot        = true
        storage_encrypted          = true
        storage_type               = "gp2"

        subnet = {
          name = "db_sn_owncloud"
        }
      }

    }
    #
    # BE CONTENT MANAGER INDEXER
    be_cm_idx = {

      ami                   = "ami-096619ae1125d3837"
      data_volume_size      = 4096
      delete_on_termination = true
      hostname              = "AIENEPRDLIIDX0"
      instance_type         = "t3a.2xlarge"
      map_migrated          = ["d-server-03o4axb9ki7vl4", "d-server-024dgo35c1v8io", "d-server-03drk2eickwh2s"]
      number_of_instances   = 3

    }
    #
    # BE CONTENT MANAGER VIEWER
    be_cm_vw = {

      ami                   = "ami-096619ae1125d3837"
      data_volume_size      = 200
      delete_on_termination = true
      hostname              = "AIENEPRDLIVWR0"
      instance_type         = "t3.large"
      map_migrated          = ["d-server-00ciby8kzrxnrm", "d-server-00ko6fjwizrspw"]
      number_of_instances   = 2

    }
    #
    # BE SOLR
    be_solr = {

      ami                   = "ami-0f8c640cd33ae9d76"
      data_volume_size      = 2048
      delete_on_termination = true
      hostname              = "AIENEPRDLISLR0"
      instance_type         = "r5d.4xlarge"
      map_migrated          = ["d-server-01968ut4kkl2om", "d-server-02jxs2yk0uy2sh", "d-server-00qxi934sppz41"]
      number_of_instances   = 3

    }
    #
    # BE ZOOKEEPER
    be_zk = {

      ami                   = "ami-076752212ac0c4bf5"
      data_volume_size      = 5
      delete_on_termination = true
      hostname              = "AIENEPRDLIZOK0"
      instance_type         = "t3.medium"
      map_migrated          = ["d-server-01968ut4kkl2om", "d-server-02jxs2yk0uy2sh", "d-server-00qxi934sppz41"]
      number_of_instances   = 3

    }
    #
    # FE CMS (WORDPRESS)
    fe_cms = {

      alb                   = "alb_int"
      ami                   = "ami-05edaf50abaaf0723"
      data_volume_size      = 50
      delete_on_termination = true
      hostname              = "AIENEPRDLIWP0"
      instance_type         = "t3.medium"
      map_migrated          = ["d-server-00wutcc3ymh9bq", "d-server-03bfe683lqco1y"]
      number_of_instances   = 2

    }
    #
    # FE WWW
    fe_www = {

      ami                   = "ami-0470da60378d198a9"
      data_volume_size      = 50
      delete_on_termination = true
      hostname              = "AIENEPRDLIWEB0"
      instance_type         = "t3.xlarge"
      map_migrated          = ["d-server-0380pm0fvcvmm0", "d-server-0342bsoqdr7lt7"]
      number_of_instances   = 2

    }
    #
    # FE APP
    fe_app = {

      ami                   = "ami-0ceb1004abb4dad87"
      data_volume_size      = 50
      delete_on_termination = true
      hostname              = "AIENEPRDLIAPP0"
      instance_type         = "t3a.2xlarge"
      map_migrated          = ["d-server-0023nc3wyt7xvh", "d-server-02v6b4sp7cjx7b", "d-server-01iq80bpnyltio"]
      number_of_instances   = 2

    }
    #
    # OWNCLOUD
    owncloud = {

      ami                   = "ami-077bc141dbe25fa9f"
      data_volume_size      = 1024
      delete_on_termination = true
      hostname              = "AIENEPRDLIOWC0"
      instance_type         = "t3a.xlarge"
      map_migrated          = ["d-server-02lzyzexibak92"]
      number_of_instances   = 1

    }
    #
    # PING FEDERATE NODES
    ping_federate = {
      number_of_instances = 2

      ami                   = "ami-0d886785213716026"
      data_volume_size      = 100
      delete_on_termination = true
      hostname              = "AIENEPRDLIPFN0"
      instance_type         = "t3.large"
      map_migrated          = ["", ""]

    }
    #
    # PING FEDERATE CONSOLE
    ping_federate_console = {
      number_of_instances = 1

      ami                   = "ami-0d886785213716026"
      data_volume_size      = 50
      delete_on_termination = true
      hostname              = "AIENEPRDLIPFC0"
      instance_type         = "t3.medium"
      map_migrated          = ["", ""]

    }
    #
    # RABBIT MQ 
    rabbit_mq = {
      broker_name             = "fe_mq"
      engine_type             = "RabbitMQ"
      engine_version          = "3.9.13"
      host_instance_type      = "mq.m5.large"
      storage_type            = "ebs"
      deployment_mode         = "SINGLE_INSTANCE"
      authentication_strategy = "simple"
      apply_immediately       = true
    }
    #
    # ELASTICACHE
    elasticache = {
      cluster_id = "fe-elasticache-cluster"
    }
    tmp_tag_fix = {
      wk_app_support_group   = "gbs-ito-ipm-lnr-app-ops"
      wk_application_bit_id  = "0418000011xf"
      wk_application_id      = "li"
      wk_application_name    = "legal intelligence"
      wk_backup_policy       = "not-applicable"
      wk_bu_code             = "b111"
      wk_business_owner      = "sjoerd.smit@legalintelligence.com"
      wk_business_unit       = "lrnth"
      wk_data_classification = "confidential"
      wk_division            = "lr"
      wk_division_code       = "d005"
      wk_environment_name    = "prd"
      wk_environment_type    = "prod"
      wk_infra_support_group = "gbs-cloud-compute-services"
      wk_patch_class         = "not-applicable"
      wk_requestor           = "norbert.de.vreede@wolterskluwer.com"
      wk_resource_class      = "storage"
      wk_technical_owner     = "norbert.de.vreede@wolterskluwer.com"
    }

  }
}
