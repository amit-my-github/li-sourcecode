variable "env" {
  # ENVIRONMENT
  default = {

    vpc_id              = "vpc-05c6c24fb5933a7c7"
    aws_account_id      = ""
    region              = "eu-west-1"
    domain_name_servers = ["10.0.0.2"]
    ntp_servers         = ["169.254.169.123"]
    availability_zones  = ["eu-west-1a", "eu-west-1b", "eu-west-1a"] # THERE ARE 3 AVAILABILITY ZONES BUT FOR TEST WE USE ONLY 2

    zone_ids = {
      public  = "ZR7C6SZBEL5WI"
      private = "Z06618978MJH5BFF2318"
    }
    #
    # ALB CONFIG
    alb = {
      enable_http2 = true
      ssl_policy   = "ELBSecurityPolicy-FS-1-2-Res-2019-08"
    }
    alb_int = {
      enable_http2 = false
      ssl_policy   = "ELBSecurityPolicy-FS-1-2-Res-2019-08"
    }
    #
    subnets = {
      private = ["subnet-0db7bac092baccc01", "subnet-00086d91331c72854", "subnet-0db7bac092baccc01"]
      dmz     = ["subnet-0db7bac092baccc01", "subnet-00086d91331c72854", "subnet-0db7bac092baccc01"]
      cre     = ["subnet-0db7bac092baccc01", "subnet-00086d91331c72854", "subnet-0db7bac092baccc01"]
      bke     = ["subnet-0db7bac092baccc01", "subnet-00086d91331c72854", "subnet-0db7bac092baccc01"]
      public  = ["subnet-0727c1bc072468a6f", "subnet-054e7e2597a572b96", "subnet-0727c1bc072468a6f"]
      edg     = ["subnet-0727c1bc072468a6f", "subnet-054e7e2597a572b96", "subnet-0727c1bc072468a6f"]
    }

    cidr_blocks = {
      private = ["10.0.1.0/24", "10.0.2.0/24"],
      bke     = ["10.0.1.0/24", "10.0.2.0/24"],
      cre     = ["10.0.1.0/24", "10.0.2.0/24"],
      public  = ["10.0.3.0/24", "10.0.4.0/24"],
      dmz     = ["10.0.3.0/24", "10.0.4.0/24"],
      edg     = ["10.0.5.0/24", "10.0.6.0/24"],
      vpn     = ["10.0.8.0/24"],

      gbs_allowed = [
        "10.39.48.0/21",  # IPM VPN
        "10.39.148.0/23", # IPM VPN
        "10.39.56.0/22",  # IPM VPN
        "10.39.142.0/24", # IPM VPN
        "10.10.12.0/23",  # L&R VPN
      ],
      allowed = [
        "82.75.197.59/32",    # HOME IP
        "185.46.212.0/23",    # ZSCALER WK
        "165.225.240.0/23",   # ZSCALER WK
        "37.74.27.211/32",    # OFFICE IP OLD WIFI
        "37.74.27.212/32",    # OFFICE IP NEW WIFI
        "180.211.102.210/32", # NINTEC OFFICE
        "202.131.103.131/32", # NINTEC OFFICE
        "113.212.84.156/32",  # NINTEC OFFICE
        "103.59.56.122/32",   # NINTEC OFFICE
        "27.109.24.242/32",   # NINTEC OFFICE
        "136.226.51.88/32",   # JENKINS
        "165.225.9.0/24",     # JENKINS
        "3.93.43.2/32",       # RANK ANALYZER
        "54.86.87.227/32",    # RANK MONITOR
        "10.8.0.0/24",        # AWS TST VPN
        "108.128.243.238/32", # AWS TST VPN
      ],
      new_relic = [
        # NR Dublin, IE
        "54.76.137.83/32", "34.241.198.127/32", "18.200.73.249/32", "99.81.135.174/32", "34.253.119.85/32", "34.242.252.249/32",
        # NR London, England, UK
        "3.9.187.63/32", "35.177.175.106/32", "3.9.92.122/32", "35.177.31.93/32", "3.9.213.212/32", "35.178.22.102/32",
        # NR Paris, FR
        "52.47.183.1/32", "52.47.151.56/32", "52.47.138.207/32",
        # NR Frankfurt, DE
        "52.58.229.238/32", "18.194.77.136/32", "35.157.232.3/32", "18.195.163.71/32", "35.158.225.167/32", "18.196.119.136/32",
        # NR Stockholm, SE
        "13.48.9.24/32", "13.48.110.136/32", "13.53.195.221/32",
        # NR Milan, IT
        "15.161.119.200/32", "15.161.69.157/32", "15.161.87.25/32",
        # WK MECHELEN
        "81.246.23.14/32"
      ],
      # CYBERARK
      cyber_ark = [
        "10.0.8.0/24" # VPN
      ],
      # EXTERNAL
      external = [
        "37.153.253.2/32",  # BOOM: SANDER
        "77.249.203.93/32", # BOOM: FABIAN OUDHAARLEM
      ]
    }

    domains = {
      api               = "api.tst.legalintelligence.com"
      files_int         = "files.tst.legalintelligence.com"
      ping_federate     = "pf.tst.legalintelligence.com"
      ping_federate_app = "pf-admin.tst.legalintelligence.com"
      private           = "int.tst"
      public            = "tst.legalintelligence.com"
      web               = "web.tst.legalintelligence.com"
      www               = "web.tst.legalintelligence.com"
    }

    names = {
      single = "t"
      short  = "tst"
      full   = "test"
      name   = "LI_TST"
    }

    tmp_tag_fix = {}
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
        identifier                 = "aienetstlimsrds"
        instance_class             = "db.m5.large"
        license_model              = "license-included"
        maintenance_window         = "tue:03:51-tue:04:21"
        major_engine_version       = "15.00"
        multi_az                   = false
        name                       = "aienetstlimsrds"
        publicly_accessible        = false
        skip_final_snapshot        = true
        storage_encrypted          = false
        storage_type               = "gp2"

        subnet = {
          name = "db_sn_li_tst"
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
        identifier                 = "aienetstlimyrds-wp"
        instance_class             = "db.t2.small"
        maintenance_window         = "tue:03:51-tue:04:21"
        multi_az                   = false
        name                       = "aienetstlimyrds-wp"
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
        identifier                 = "aienetstlimyrds-oc"
        instance_class             = "db.t2.small"
        maintenance_window         = "tue:03:51-tue:04:21"
        multi_az                   = false
        name                       = "aienetstlimyrds-oc"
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
      number_of_instances = 1

      ami                   = "ami-07aa67614bc480cfc"
      data_volume_size      = 2048
      delete_on_termination = true
      hostname              = "AIENETSTLIIDX0"
      instance_type         = "r5.large"
      map_migrated          = ["_", "_"]

    }
    #
    # BE CONTENT MANAGER VIEWER
    be_cm_vw = {
      number_of_instances = 1

      ami                   = "ami-07aa67614bc480cfc"
      data_volume_size      = 200
      delete_on_termination = true
      hostname              = "AIENETSTLIVWR0"
      instance_type         = "t2.large"
      map_migrated          = ["_"]

    }
    #
    # BE SOLR
    be_solr6 = {
      number_of_instances = 1

      ami                   = "ami-0186687858530f2cc"
      ansible_playbook      = "configure_solr.yml"
      delete_on_termination = true
      instance_type         = "m5n.xlarge"
      map_migrated          = ["_"]

    }
    #
    # BE SOLR 8
    be_solr = {
      number_of_instances = 3

      ami                   = "ami-0010eba2ce2c91873"
      ansible_playbook      = "deploy_be_solr.yml"
      data_volume_size      = 2048
      delete_on_termination = true
      hostname              = "AIENETSTLISLR0"
      instance_type         = "m5n.xlarge"
      map_migrated          = ["_", "_", "_"]

    }
    #
    # BE ZOOKEEPER
    be_zk = {
      number_of_instances = 3

      ami                   = "ami-0cd2d8f47956aa4c8"
      data_volume_size      = 5
      delete_on_termination = true
      hostname              = "AIENETSTLIZOK0"
      instance_type         = "t3.medium"
      map_migrated          = ["_", "_", "_"]

    }
    #
    # FE CMS (WORDPRESS)
    fe_cms = {
      number_of_instances = 1

      ami                   = "ami-0f5091bc036a89f74"
      data_volume_size      = 50
      delete_on_termination = true
      hostname              = "AIENETSTLIWP0"
      instance_type         = "t2.micro"
      map_migrated          = ["_"]

    }
    #
    # FE WWW
    fe_www = {
      number_of_instances = 1

      ami                   = "ami-0db6b0e0bcf88adbb"
      data_volume_size      = 50
      delete_on_termination = true
      hostname              = "AIENETSTLIWEB0"
      instance_type         = "t3.medium"
      map_migrated          = ["_"]

    }
    #
    # FE APP
    fe_app = {
      number_of_instances = 1

      ami                   = "ami-064ad1e28f55299e3"
      data_volume_size      = 50
      delete_on_termination = true
      hostname              = "AIENETSTLIAPP0"
      instance_type         = "m5a.large"
      map_migrated          = ["_"]

    }
    #
    # OWNCLOUD
    owncloud = {
      number_of_instances = 0

      ami                   = "ami-077bc141dbe25fa9f"
      data_volume_size      = 1024
      delete_on_termination = true
      hostname              = "AIENETSTLIOWC0"
      instance_type         = "t3.small"
      map_migrated          = ["d-server-02lzyzexibak92"]

    }
    #
    # PING FEDERATE NODES
    ping_federate = {
      number_of_instances = 0

      ami                   = "ami-0adb5c83b4eac0ae7"
      data_volume_size      = 100
      delete_on_termination = true
      hostname              = "AIENETSTLIPFN0"
      instance_type         = "t3.medium"
      map_migrated          = ["", ""]

    }
    #
    # PING FEDERATE CONSOLE
    ping_federate_console = {
      number_of_instances = 0

      ami                   = "ami-0adb5c83b4eac0ae7"
      data_volume_size      = 50
      delete_on_termination = true
      hostname              = "AIENETSTLIPFC0"
      instance_type         = "t3.small"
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
      cluster_id = "fe-elasticache-cluster-tst"
    }
  }
}
