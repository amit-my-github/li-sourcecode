# DISASTER RECOVERY
variable "env" {

  default = {

    vpc_id              = "vpc-0f68bb86152d6e9fc"
    region              = "eu-central-1"
    domain_name_servers = ["AmazonProvidedDNS"]
    ntp_servers         = ["169.254.169.123"]
    availability_zones  = ["eu-central-1a", "eu-central-1b", "eu-central-1a"]

    zone_ids = {
      public  = "Z074779539CQGR7DWRVWA"
      private = "Z06422332OIW2FTKE4E3B"
    }
    # ALB CONFIG
    alb = {
      enable_http2 = true
      ssl_policy   = "ELBSecurityPolicy-FS-1-2-Res-2020-10"
    }
    alb_int = {
      enable_http2 = false
      ssl_policy   = "ELBSecurityPolicy-FS-1-2-Res-2020-10"
    }
    # GBS SECURITY GROUPS
    gbs_security_groups = {
      bke = ["AIENE-D005-B255-NSG-DRE1-BKE1", "AIRW1-LNR-Prod1-NSG-BE1"]
      cre = ["AIENE-D005-B255-NSG-DRE1-CRE1", "AIRW1-LNR-Prod1-NSG-CORE1"]
      dmz = ["AIENE-D005-B255-NSG-DRE1-DMZ1", "AIRW1-LNR-Prod1-NSG-DMZ1"]
      edg = ["AIENE-D005-B255-NSG-DRE1-EDG1", "AIRW1-LNR-Prod1-NSG-EDGE1"]
    }
    #
    # SUBNETS
    subnets = {
      bke = ["subnet-0bcf58671c74492a9", "subnet-02370fcd61506981c", "subnet-0bcf58671c74492a9"]
      cre = ["subnet-0701d1adeb65a863b", "subnet-0b20d857c8eaaf9db", "subnet-0701d1adeb65a863b"]
      dmz = ["subnet-0138fedf63ac5d5f6", "subnet-05b57f65fc283f24e", "subnet-0138fedf63ac5d5f6"]
      edg = ["subnet-0eed9058c9cb68497", "subnet-0bd6e895865b8d10f", "subnet-0eed9058c9cb68497"]
    }

    cidr_blocks = {
      bke = ["10.116.67.128/27", "10.116.67.192/27"],
      dmz = ["10.116.66.128/27", "10.116.66.192/27"],
      cre = ["10.116.66.0/26", "10.116.66.64/26"],
      edg = ["10.116.67.0/27", "10.116.67.64/27"],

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
        "10.242.6.70/32"   # CYBERARK 
      ],

      gbs_allowed = [
        "10.39.48.0/21",
        "10.236.4.152/32", # GBS GRAFANA MONITORING
        # "185.46.212.0/23",  # ZSCALER WK
        # "165.225.240.0/23", # ZSCALER WK
      ]
      # EXTERNAL
      allowed_ext = [
        "0.0.0.0/0"
      ]

      allowed_int = [
        "84.31.115.243/32",  # HOME IP
        "10.10.10.0/23",     # VPN WK
        "10.10.12.0/23",     # VPN L&R
        "10.235.220.125/32", # RICHARD KOOT
        "10.230.64.214/32",  # Manish Solanski, Gateway
        "10.230.65.92/32",   # Bhavnik, Gateway
        "10.230.66.117/32",  # Jaimin Patel, Gateway
        "10.230.70.108/32",  # Amit Gupta, Gateway
        "10.230.71.45/32",   # Levon Aloyan AWS WorkSpace
        "10.235.205.20/32",  # Tigran Gyozalyan  Workspace
        "10.235.219.64/32",  # Hayk Aloyan AWS Workspace
        "10.246.17.178/32",  # Abhay Wadnere 
        "10.230.68.121/32",  # Gagik Sargyan
        "10.235.205.72/32",  # Varduhi Karapetyan
        "10.230.65.211/32",  # Avdalyan, Sergey 
        "10.230.69.182/32",  # Kulatayev, Magzhan
      ],

      eips = [
        "3.67.237.188/32",
        "35.156.140.99/32"
      ]
    }

    domains = {
      api               = "api.dre.legalintelligence.com"
      files_int         = "files.dre.legalintelligence.com"
      ping_federate     = "pf.dre.legalintelligence.com"
      ping_federate_app = "pf-admin.dre.legalintelligence.com"
      private           = "int.dre"
      public            = "dre.legalintelligence.com"
      web               = "web.dre.legalintelligence.com"
      # ms_api            = "ms-api.dre.legalintelligence.com"
    }

    names = {
      single = "r"
      short  = "dre"
      full   = "Disaster Recovery"
      name   = "LI_DRE"
    }

    #
    # DATABASES
    databases = {

      fe_ui_db = {
        allocated_storage          = 500
        max_allocated_storage      = 1000
        apply_immediately          = true
        auto_minor_version_upgrade = true
        backup_retention_period    = 14
        deletion_protection        = true
        engine                     = "sqlserver-web"
        engine_version             = "15.00.4073.23.v1"
        identifier                 = "aienedrelimsrds"
        instance_class             = "db.m5.large"
        license_model              = "license-included"
        maintenance_window         = "tue:03:51-tue:04:21"
        major_engine_version       = "15.00"
        multi_az                   = true
        name                       = "aienedrelimsrds"
        publicly_accessible        = false
        skip_final_snapshot        = true
        storage_encrypted          = false
        storage_type               = "gp2"

        subnet = {
          name = "db_sn_li_dre"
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
        identifier                 = "aienedrelimyrds-wp"
        instance_class             = "db.t2.small"
        maintenance_window         = "tue:03:51-tue:04:21"
        multi_az                   = false
        name                       = "aienedrelimyrds-wp"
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
        identifier                 = "aienedrelimyrds-oc"
        instance_class             = "db.t2.small"
        maintenance_window         = "tue:03:51-tue:04:21"
        multi_az                   = false
        name                       = "aienedrelimyrds-oc"
        parameter_group_name       = "db-pg-mysql-oc"
        publicly_accessible        = false
        skip_final_snapshot        = true
        storage_encrypted          = true
        storage_type               = "gp2"

        subnet = {
          name = "db_sn_owncloud"
        }
      }

      dynamodb_pingfederate = {
        table_name     = "pf_oidc_db"
        read_capacity  = ""
        write_capacity = ""
      }
    }

    # BE CONTENT MANAGER INDEXER

    be_cm_idx = {
      number_of_instances = 1

      ami                   = "ami-0d10c6bb77ee78775"
      data_volume_size      = 4096
      delete_on_termination = true
      hostname              = "AIENEDRELIIDX0"
      instance_type         = "t3a.2xlarge"
      map_migrated          = ["d-server-03o4axb9ki7vl4", "d-server-024dgo35c1v8io", "d-server-03drk2eickwh2s"]

    }
    #
    # BE CONTENT MANAGER VIEWER
    be_cm_vw = {
      number_of_instances = 1

      ami                   = "ami-0d10c6bb77ee78775"
      data_volume_size      = 200
      delete_on_termination = true
      hostname              = "AIENEDRELIVWR0"
      instance_type         = "t3.large"
      map_migrated          = ["d-server-00ciby8kzrxnrm", "d-server-00ko6fjwizrspw"]

    }
    #
    # BE SOLR
    be_solr = {
      number_of_instances = 3

      ami                   = "ami-0f24b98c30c975457"
      data_volume_size      = 2048
      delete_on_termination = true
      hostname              = "AIENEDRELISLR0"
      instance_type         = "r5d.4xlarge"
      map_migrated          = ["d-server-01968ut4kkl2om", "d-server-02jxs2yk0uy2sh", "d-server-00qxi934sppz41"]

    }
    #
    # BE ZOOKEEPER
    be_zk = {
      number_of_instances = 3

      data_volume_size      = 5
      ami                   = "ami-03e8982462969c367"
      delete_on_termination = true
      hostname              = "AIENEDRELIZOK0"
      instance_type         = "t3.medium"
      map_migrated          = ["d-server-01968ut4kkl2om", "d-server-02jxs2yk0uy2sh", "d-server-00qxi934sppz41"]

    }
    #
    # FE CMS (WORDPRESS)
    fe_cms = {
      number_of_instances = 1

      ami                   = "ami-0ba6829642a4e9248"
      delete_on_termination = true
      hostname              = "AIENEDRELIWP0"
      instance_type         = "t3.small"
      map_migrated          = ["--", "--"]
      alb                   = "alb_int"
    }
    # #
    # # FE WWW
    fe_www = {
      number_of_instances = 1

      ami                   = "ami-0c179a1478fa6d1e6"
      data_volume_size      = 50
      delete_on_termination = true
      hostname              = "AIENEDRELIWEB0"
      instance_type         = "t3.xlarge"
      map_migrated          = ["d-server-0380pm0fvcvmm0", "d-server-0342bsoqdr7lt7"]

    }
    #
    # FE APP
    fe_app = {
      number_of_instances = 1

      ami                   = "ami-0527513c98bd955dc"
      data_volume_size      = 50
      delete_on_termination = true
      hostname              = "AIENEDRELIAPP0"
      instance_type         = "t3a.2xlarge"
      map_migrated          = ["d-server-0023nc3wyt7xvh", "d-server-02v6b4sp7cjx7b", "d-server-01iq80bpnyltio"]

    }
    #
    # OWNCLOUD
    owncloud = {
      number_of_instances = 0

      ami                   = "ami-04a79b61dc21e8cdc"
      data_volume_size      = 1024
      delete_on_termination = true
      hostname              = "AIENEDRELIOWC0"
      instance_type         = "t3.small"
      map_migrated          = ["d-server-02lzyzexibak92"]

    }
    #
    # PING FEDERATE NODES
    ping_federate = {
      number_of_instances = 0

      ami                   = "ami-0a9023ffa28b712f0"
      data_volume_size      = 100
      delete_on_termination = true
      hostname              = "AIENEDRELIPFN0"
      instance_type         = "t3a.xlarge"
      map_migrated          = ["", ""]

    }
    #
    # PING FEDERATE CONSOLE
    ping_federate_console = {
      number_of_instances = 0

      ami                   = "ami-0a9023ffa28b712f0"
      data_volume_size      = 50
      delete_on_termination = true
      hostname              = "AIENEDRELIPFC0"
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
      cluster_id = "fe-elasticache-cluster-dre"
    }
  }
}
