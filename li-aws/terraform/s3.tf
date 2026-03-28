#
# LOG BUCKET
resource "aws_s3_bucket" "li_logs_bucket" {
  bucket = "li-aws-logs"
}

resource "aws_s3_bucket_acl" "li_logs_bucket" {
  bucket = aws_s3_bucket.li_logs_bucket.id
  acl    = "log-delivery-write"
}
#
# LI_CONTENT
resource "aws_s3_bucket" "li_content" {
  bucket = "li-content-${var.env.names.single}"

  lifecycle {
    prevent_destroy = false
  }

  tags = {
    Name = "S3 li_content Bucket ${var.env.names.full}"
  }
}

resource "aws_s3_bucket_versioning" "li_content" {
  bucket = aws_s3_bucket.li_content.id
  versioning_configuration {
    status = "Enabled"
  }
}

resource "aws_s3_bucket_server_side_encryption_configuration" "li_content" {
  bucket = aws_s3_bucket.li_content.bucket

  rule {
    apply_server_side_encryption_by_default {
      sse_algorithm = "aws:kms"
    }
  }
}

resource "aws_s3_bucket_logging" "li_content" {
  bucket = aws_s3_bucket.li_content.id

  target_bucket = aws_s3_bucket.li_logs_bucket.id
  target_prefix = "logs/li-content/"
}

resource "aws_s3_bucket_public_access_block" "li_content" {
  bucket = aws_s3_bucket.li_content.id

  block_public_acls       = true
  block_public_policy     = true
  ignore_public_acls      = true
  restrict_public_buckets = true
}

resource "aws_s3_object" "li_apollo" {
  bucket                 = aws_s3_bucket.li_content.id
  acl                    = "private"
  key                    = "li-apollo/"
  content_type           = "application/x-directory"
  server_side_encryption = "AES256"
}



