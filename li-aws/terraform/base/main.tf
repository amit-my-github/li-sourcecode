# S3 BACKEND BUCKET
resource "aws_s3_bucket" "s3li" {
  bucket = "${var.env.names.short}-gbsliterraform"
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
    prevent_destroy = false
  }

  tags = {
    Name = "S3 Infra Bucket ${var.env.names.full}"
  }
}

# SECURE S3 BUCKET
resource "aws_s3_bucket_public_access_block" "s3li" {
  bucket = aws_s3_bucket.s3li.id

  block_public_acls       = true
  block_public_policy     = true
  ignore_public_acls      = true
  restrict_public_buckets = true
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
