variable "env" {
  default = {

    vpc_id               = "vpc-0f68bb86152d6e9fc"
    aws_account_id       = "174092344161"
    region               = "eu-central-1"
    availability_zones   = ["eu-central-1a", "eu-central-1b", "eu-central-1a"]
    enable_dns_hostnames = true
    enable_dns_support   = true
    efs_ips              = ["10.116.66.28", "10.116.66.71"]

    domains = {
      mail    = "mail.dre.legalintelligence.com"
      public  = "dre.legalintelligence.com"
      private = "int.dre"
    }

    zone_ids = {
      public  = "Z074779539CQGR7DWRVWA"
      private = "Z06422332OIW2FTKE4E3B"
    }

    subnets = {
      bke = ["subnet-0bcf58671c74492a9", "subnet-02370fcd61506981c", "subnet-0bcf58671c74492a9"]
      cre = ["subnet-0701d1adeb65a863b", "subnet-0b20d857c8eaaf9db", "subnet-0701d1adeb65a863b"]
      dmz = ["subnet-0138fedf63ac5d5f6", "subnet-05b57f65fc283f24e", "subnet-0138fedf63ac5d5f6"]
      edg = ["subnet-0eed9058c9cb68497", "subnet-0bd6e895865b8d10f", "subnet-0eed9058c9cb68497"]
    }

    cidr_blocks = {
      bke = ["10.116.67.128/27", "10.116.67.192/27"]
      cre = ["10.116.66.0/26", "10.116.66.64/26"]
      dmz = ["10.116.66.128/27", "10.116.66.192/27"]
      edg = ["10.116.67.0/27", "10.116.67.64/27"]

      gbs_allowed = [
        "10.10.12.0/23",   # L&R VPN
        "10.118.32.0/19",  # VPN CIDER Ranges
        "10.124.0.0/16",   # VPN CIDER Ranges
        "10.134.64.0/19",  # VPN CIDER Ranges
        "10.141.32.0/19",  # VPN CIDER Ranges
        "10.225.104.0/21", # AWS Workspace CIDER Ranges
        "10.225.96.0/21",  # AWS Workspace CIDER Ranges
        "10.230.52.0/22",  # VPN CIDER Ranges
        "10.235.192.0/21", # AWS Workspace CIDER Ranges
        "10.235.200.0/21", # AWS Workspace CIDER Ranges
        "10.235.212.0/22", # AWS Workspace CIDER Ranges
        "10.235.216.0/22", # AWS Workspace CIDER Ranges
        "10.235.220.0/24", # AWS Workspace CIDER Ranges
        "10.235.221.0/24", # AWS Workspace CIDER Ranges
        "10.235.80.0/22",  # AWS Workspace CIDER Ranges
        "10.244.100.0/22", # VPN CIDER Ranges
        "10.39.126.0/23",  # BARI OFFICE
        "10.39.142.0/24",  # IPM VPN
        "10.39.148.0/23",  # IPM VPN
        "10.39.48.0/21",   # IPM VPN
        "10.39.49.140/32", # VPN IPM
        "10.39.56.0/22",   # IPM VPN
      ],

      allowed = [
        "185.46.212.145/32", # ZSCALER WK
        "10.10.12.0/24",     # VPN L&R
      ]
    }

    windows = {
      admin = {
        name = "Administrator"
      }
      user = {
        name = "li-dre"
      }
      nintec = {
        name = "nintec-dre"
      }
      gbs = {
        name = "gbs-dre"
      }
    }

    names = {
      single = "r"
      short  = "dre"
      full   = "recovery"
    }

    map_migrated = "d-server-"

  }
}
