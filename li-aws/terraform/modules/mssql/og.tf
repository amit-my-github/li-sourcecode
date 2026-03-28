# CREATE DB OPTION GROUP
resource "aws_db_option_group" "db_option_group" {
  name                     = "db-option-group-${var.database.engine}-${var.db_env.names.single}"
  option_group_description = "Database option group mssql ${var.db_env.names.full}"
  engine_name              = var.database.engine
  major_engine_version     = var.database.major_engine_version

  option {
    option_name = "SQLSERVER_BACKUP_RESTORE"

    option_settings {
      name  = "IAM_ROLE_ARN"
      value = aws_iam_role.mssql_backup_restore.arn
    }
  }

  tags = {
    Environment = var.db_env.names.full
  }
}
