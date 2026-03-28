# VPC
resource "aws_vpc" "vpc" {
  cidr_block           = var.env.cidr_block
  enable_dns_hostnames = var.env.enable_dns_hostnames
  enable_dns_support   = var.env.enable_dns_support

  tags = {
    Name = var.env.names.full
  }
}
# S3 BACKEND BUCKET
resource "aws_s3_bucket" "s3li" {
  bucket = "li-aws-${var.env.names.single}"
  acl    = "private"

  versioning {
    enabled = true
  }

  server_side_encryption_configuration {
    rule {
      apply_server_side_encryption_by_default {
        sse_algorithm = "aws:kms"
      }
    }
  }

  lifecycle {
    prevent_destroy = true
  }

  tags = {
    Name = "S3 Infra Bucket ${var.env.names.full}"
  }
}
# DYNAMODB TABLES
resource "aws_dynamodb_table" "terraform" {
  name           = "tf-lock-${var.env.names.short}"
  read_capacity  = 5
  write_capacity = 5
  hash_key       = "LockID"

  attribute {
    name = "LockID"
    type = "S"
  }
}
# BASE
resource "aws_dynamodb_table" "terraform_base" {
  name           = "tf-lock-${var.env.names.short}-base"
  read_capacity  = 5
  write_capacity = 5
  hash_key       = "LockID"

  attribute {
    name = "LockID"
    type = "S"
  }
}
