terraform {
  required_version = ">= 1.0.6"
  required_providers {
    aws = {
      version = "~> 3.60.0"
      source  = "hashicorp/aws"
    }
    tls = {
      version = "~> 3.1.0"
    }
    template = {
      version = "~> 2.2.0"
    }
  }

  # UNCOMMENT THIS AFTER S3 TABLE IS CREATED
  backend "s3" {
    encrypt        = true
    bucket         = "li-aws-t"
    dynamodb_table = "tf-lock-tst-base"
    key            = "state/tst/base/terraform.tfstate"
  }

}

provider "aws" {
  region                  = var.env.region
  shared_credentials_file = "~/.aws/credentials"
}
