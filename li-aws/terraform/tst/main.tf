terraform {
  required_version = "~> 1.3.1"

  required_providers {
    aws = {
      version = "~> 4.17.1"
      source  = "hashicorp/aws"
    }
    tls = {
      version = "~> 3.1.0"
    }
    template = {
      version = "~> 2.2.0"
    }
  }

  backend "s3" {
    encrypt        = true
    bucket         = "li-aws-t"
    dynamodb_table = "tf-lock-tst"
    key            = "state/tst/terraform.tfstate"
  }

}
