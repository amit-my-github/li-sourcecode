# APOLLO
resource "aws_iam_user" "li_apollo" {
  name = "li-apollo"
  path = "/li-users/"

  tags = {
    Environment  = var.env.names.short
    User_context = "S3 Apollo"
  }
}

data "aws_iam_policy_document" "li_apollo_rw" {
  statement {
    actions = [
      "s3:ListBucket",
      "s3:ListAllMyBuckets"
    ]
    resources = ["*"]
    effect    = "Allow"
    sid       = "VisualEditor0"
  }
  statement {
    actions = [
      "s3:PutObject",
      "s3:GetObject",
      "s3:ListBucket",
      "s3:DeleteObject"
    ]
    resources = ["${aws_s3_bucket.li_content.arn}/li-apollo/*"]
    effect    = "Allow"
    sid       = "VisualEditor1"
  }
}

resource "aws_iam_policy" "li_apollo_rw" {
  name        = aws_iam_user.li_apollo.name
  description = "Read Write policy for Apollo user"
  policy      = data.aws_iam_policy_document.li_apollo_rw.json
}

resource "aws_iam_user_policy_attachment" "li_apollo" {
  user       = aws_iam_user.li_apollo.name
  policy_arn = aws_iam_policy.li_apollo_rw.arn
}
