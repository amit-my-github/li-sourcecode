variable "env" {
  default = {

    vpc_id               = "vpc-05c6c24fb5933a7c7"
    region               = "eu-west-1"
    aws_account_id       = "298549644977"
    cidr_block           = "10.0.0.0/16"
    availability_zones   = ["eu-west-1a", "eu-west-1b", "eu-west-1a"]
    enable_dns_hostnames = true
    enable_dns_support   = true
    bastion_ami          = "ami-0e4f09df162f24b59"
    efs_ips              = ["10.0.1.89", "10.0.2.230"]

    zone_ids = {
      public  = "ZR7C6SZBEL5WI"
      private = "Z06618978MJH5BFF2318"
    }

    subnets = {
      # private = ["subnet-0db7bac092baccc01", "subnet-00086d91331c72854", "subnet-0db7bac092baccc01"]
      # bke = ["subnet-0db7bac092baccc01", "subnet-00086d91331c72854", "subnet-0db7bac092baccc01"]
      # public  = ["subnet-0727c1bc072468a6f", "subnet-054e7e2597a572b96", "subnet-0727c1bc072468a6f"]
      bke = ["subnet-0727c1bc072468a6f", "subnet-054e7e2597a572b96", "subnet-0727c1bc072468a6f"]
      # dmz     = ["subnet-0727c1bc072468a6f", "subnet-054e7e2597a572b96", "subnet-0727c1bc072468a6f"]
      # edg     = ["subnet-0727c1bc072468a6f", "subnet-054e7e2597a572b96", "subnet-0727c1bc072468a6f"]
    }

    domains = {
      mail    = "mail.tst.legalintelligence.com"
      public  = "tst.legalintelligence.com"
      private = "int.tst"
    }

    cidr_blocks = {
      private = ["10.0.1.0/24", "10.0.2.0/24"],
      public  = ["10.0.3.0/24", "10.0.4.0/24"],
      bke     = ["10.0.3.0/24", "10.0.4.0/24"],

      allowed = [
        "82.75.197.59/32",   # HOME IP
        "37.74.27.211/32",   # OFFICE IP OLD WIFI
        "37.74.27.212/32",   # OFFICE IP NEW WIFI
        "165.225.9.0/24",    # JENKINS
        "136.226.51.0/24",   # JENKINS
        "92.223.210.246/32", # IPM IP
      ]

      gbs_allowed = [
        "82.75.197.59/32",   # HOME IP
        "37.74.27.211/32",   # OFFICE IP OLD WIFI
        "37.74.27.212/32",   # OFFICE IP NEW WIFI
        "165.225.9.0/24",    # JENKINS
        "136.226.51.0/24",   # JENKINS
        "92.223.210.246/32", # IPM IP
      ]

    }

    windows = {
      admin = {
        name = "Administrator"
      }
      user = {
        name = "li-tst"
      }
      nintec = {
        name = "nintec-tst"
      }
      gbs = {
        name = "gbs-tst"
      }
    }

    names = {
      single = "t"
      short  = "tst"
      full   = "test"
    }

    map_migrated = ""

  }
}
