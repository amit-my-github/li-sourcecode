terraform {
  required_version = ">= 1.0.6"

  required_providers {
    aws = {
      version = "~> 3.60.0"
      source  = "hashicorp/aws"
    }
    tls = {
      version = ">= 3.1.0"
    }
    template = {
      version = ">= 2.2.0"
    }
  }


  backend "s3" {
    encrypt        = true
    bucket         = "prd-gbsliterraform"
    dynamodb_table = "tf-lock-prd"
    key            = "state/prd/terraform.tfstate"
  }
}
