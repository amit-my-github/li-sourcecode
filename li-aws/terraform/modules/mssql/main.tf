
# GET PARAMETERS FROM STORE
data "aws_ssm_parameter" "db_time_zone" {
  name = "/${var.db_env.names.short}/time_zone_windows"
}
data "aws_ssm_parameter" "db_password" {
  name = "/${var.db_env.names.short}/db/${replace(var.database.name, "-", "_")}/admin/password"
}
data "aws_ssm_parameter" "db_user" {
  name = "/${var.db_env.names.short}/db/${replace(var.database.name, "-", "_")}/admin/user"
}
# CREATE DB INSTANCE
resource "aws_db_instance" "database" {
  allocated_storage                     = var.database.allocated_storage
  max_allocated_storage                 = var.database.max_allocated_storage
  apply_immediately                     = var.database.apply_immediately
  auto_minor_version_upgrade            = var.database.auto_minor_version_upgrade
  backup_retention_period               = var.database.backup_retention_period
  db_subnet_group_name                  = aws_db_subnet_group.sn_mssql.name
  deletion_protection                   = var.database.deletion_protection
  engine                                = var.database.engine
  license_model                         = var.database.license_model
  engine_version                        = var.database.engine_version
  identifier                            = var.database.identifier
  instance_class                        = var.database.instance_class
  multi_az                              = var.database.multi_az
  maintenance_window                    = var.database.maintenance_window
  performance_insights_enabled          = true
  performance_insights_retention_period = 7
  option_group_name                     = aws_db_option_group.db_option_group.id
  password                              = data.aws_ssm_parameter.db_password.value
  publicly_accessible                   = var.database.publicly_accessible
  skip_final_snapshot                   = var.database.skip_final_snapshot
  storage_encrypted                     = var.database.storage_encrypted
  storage_type                          = var.database.storage_type
  username                              = data.aws_ssm_parameter.db_user.value
  vpc_security_group_ids                = var.db_env.vpc_security_group_ids

  timeouts {
    create = var.db_env.timeouts.create
    update = var.db_env.timeouts.update
    delete = var.db_env.timeouts.delete
  }

  lifecycle {
    ignore_changes = [
      tags["latest_restorable_time"],
      tags["dr_current_snapshot"],
      tags["SourceSnapshoName"]
    ]
  }

  tags = {
    Name        = var.database.name
    Environment = var.db_env.names.full
  }
}
# STORE DB ENDPOINT
resource "aws_ssm_parameter" "ssm_parameter" {

  name        = "/${var.db_env.names.short}/endpoints/${replace(var.database.name, "-", "_")}"
  description = "Database Endpoint for: ${var.database.name}"
  type        = "String"
  value       = aws_db_instance.database.address
  overwrite   = true

  tags = {
    Environment = var.db_env.names.full
  }
}
