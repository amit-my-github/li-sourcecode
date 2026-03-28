terraform {
  required_version = "~> 1.5.0"

  required_providers {
    aws = {
      version = "~> 4.50.0"
      source  = "hashicorp/aws"
    }
    tls = {
      version = "~> 4.0.4"
    }
    template = {
      version = "~> 2.2.0"
    }
  }


  backend "s3" {
    encrypt        = true
    bucket         = "dre-gbsliterraform"
    dynamodb_table = "tf-lock-dre"
    key            = "state/dre/terraform.tfstate"
    region         = "eu-central-1"
  }
}
