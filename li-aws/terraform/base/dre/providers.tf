terraform {
  required_version = ">= 0.13"
  required_providers {
    aws = {
      version = "~> 3.10.0"
      source  = "hashicorp/aws"
    }
    tls = {
      version = "~> 3.0.0"
    }
    template = {
      version = "~> 2.2.0"
    }
  }

  # UNCOMMENT THIS AFTER S3 TABLE IS CREATED
  backend "s3" {
    encrypt        = true
    bucket         = "dre-gbsliterraform"
    dynamodb_table = "tf-lock-dre-base"
    key            = "state/dre/base/terraform.tfstate"
  }

}

provider "aws" {
  region                  = var.env.region
  shared_credentials_file = "~/.aws/credentials"
}
