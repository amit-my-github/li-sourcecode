# MSSQL RESTORE ROLE
resource "aws_iam_role" "mssql_backup_restore" {
  name               = "LI-MSSQL-BACKUP-RESTORE-${upper(var.db_env.names.short)}"
  description        = "IAM Role to enable BACKUP/RESTORE to/from S3 ${var.db_env.names.full}"
  assume_role_policy = <<EOF
{
    "Version": "2012-10-17",
    "Statement":
    [{
        "Effect": "Allow",
        "Principal": {"Service":  "rds.amazonaws.com"},
        "Action": "sts:AssumeRole"
    }]
}
EOF

  tags = {
    tag-key     = "LI-MSSQL-BACKUP-RESTORE-${upper(var.db_env.names.short)}"
    Environment = var.db_env.names.full
  }
}
#
resource "aws_iam_policy" "mssql_backup_restore" {
  name        = "LI-MSSQL-BACKUP-RESTORE-${upper(var.db_env.names.short)}"
  path        = "/"
  description = "LI Policy enables the use of Backup and Restore to and from S3"

  policy = <<EOF
{
    "Version": "2012-10-17",
    "Statement":
    [
        {
        "Effect": "Allow",
        "Action":
            [
                "s3:ListBucket",
                "s3:GetBucketLocation"
            ],
        "Resource": "arn:aws:s3:::li-aws-${var.db_env.names.single}"
        },
        {
        "Effect": "Allow",
        "Action":
            [
                "s3:GetObject",
                "s3:PutObject",
                "s3:ListMultipartUploadParts",
                "s3:AbortMultipartUpload"
            ],
        "Resource": "arn:aws:s3:::li-aws-${var.db_env.names.single}/backups/*"
        }
    ]
}
EOF
}

resource "aws_iam_role_policy_attachment" "mssql_backup_restore" {
  role       = aws_iam_role.mssql_backup_restore.name
  policy_arn = aws_iam_policy.mssql_backup_restore.arn
}
