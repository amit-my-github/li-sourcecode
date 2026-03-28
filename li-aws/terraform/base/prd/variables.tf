variable "env" {
  default = {

    vpc_id               = "vpc-049e7f90f69be69fc"
    aws_account_id       = "174092344161"
    region               = "eu-west-1"
    availability_zones   = ["eu-west-1a", "eu-west-1b", "eu-west-1a"]
    enable_dns_hostnames = true
    enable_dns_support   = true
    efs_ips              = ["10.117.12.14", "10.117.12.80"]

    domains = {
      mail    = "mail.legalintelligence.com"
      public  = "prd.legalintelligence.com"
      www     = "www.legalintelligence.com"
      private = "int.prd"
    }

    zone_ids = {
      public  = "Z00257773GL9PJD0AIAYU"
      private = "Z055613611Z4JPGHOMSI0"
    }

    subnets = {
      bke = ["subnet-0a576c5656f1ddbfa", "subnet-0e623b9d73800b998", "subnet-0a576c5656f1ddbfa"]
      cre = ["subnet-02fff403ed379487e", "subnet-09b5b8a62d8d1df0c", "subnet-02fff403ed379487e"]
      dmz = ["subnet-0a837754a35bc0529", "subnet-0bcef12950c38b69c", "subnet-0a837754a35bc0529"]
      edg = ["subnet-0a04c99a4732d3ec4", "subnet-0fbebc66248c4d5cf", "subnet-0a04c99a4732d3ec4"]
    }

    cidr_blocks = {
      bke = ["10.117.13.128/27", "10.117.13.192/27"]
      cre = ["10.117.12.0/26", "10.117.12.64/26"]
      dmz = ["10.117.12.128/27", "10.117.12.192/27"]
      edg = ["10.117.13.0/27", "10.117.13.64/27"]

      gbs_allowed = [
        "10.39.48.0/21",  # IPM VPN
        "10.39.148.0/23", # IPM VPN
        "10.39.56.0/22",  # IPM VPN
        "10.39.142.0/24", # IPM VPN
        "10.10.12.0/23",  # L&R VPN
      ],
    }

    windows = {
      admin = {
        name = "Administrator"
      }
      user = {
        name = "li-prd"
      }
      nintec = {
        name = "nintec-prd"
      }
      gbs = {
        name = "gbs-prd"
      }
    }

    names = {
      single = "p"
      short  = "prd"
      full   = "production"
    }

    map_migrated = "d-server-"

  }
}
