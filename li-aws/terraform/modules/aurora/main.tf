# CREATE DB INSTANCE
data "aws_ssm_parameter" "db_password" {
  name = "/${var.db_env.names.short}/db/${var.database.name}/admin/password"
}
data "aws_ssm_parameter" "db_user" {
  name = "/${var.db_env.names.short}/db/${var.database.name}/admin/user"
}
resource "aws_db_instance" "database" {
  allocated_storage          = var.database.allocated_storage
  apply_immediately          = var.database.apply_immediately
  auto_minor_version_upgrade = var.database.auto_minor_version_upgrade
  backup_retention_period    = var.database.backup_retention_period
  db_subnet_group_name       = aws_db_subnet_group.aurora_subnet_group.name
  deletion_protection        = var.database.deletion_protection
  engine                     = var.database.engine
  engine_version             = var.database.engine_version
  identifier                 = var.database.identifier
  instance_class             = var.database.instance_class
  maintenance_window         = var.database.maintenance_window
  multi_az                   = var.database.multi_az
  parameter_group_name       = aws_db_parameter_group.aurora_parameters.name
  password                   = data.aws_ssm_parameter.db_password.value
  publicly_accessible        = var.database.publicly_accessible
  skip_final_snapshot        = var.database.skip_final_snapshot
  storage_encrypted          = var.database.storage_encrypted
  storage_type               = var.database.storage_type
  username                   = data.aws_ssm_parameter.db_user.value
  vpc_security_group_ids     = var.db_env.vpc_security_group_ids

  timeouts {
    create = var.db_env.timeouts.create
    update = var.db_env.timeouts.update
    delete = var.db_env.timeouts.delete
  }

  tags = {
    Name        = var.database.name
    Environment = var.db_env.names.full
  }

  lifecycle {
    prevent_destroy = true
  }
}
# STORE DB ADDRESS
resource "aws_ssm_parameter" "db_endpoint" {
  name        = "/${var.db_env.names.short}/endpoints/${var.database.name}"
  description = "Database Address for: ${var.database.name}"
  type        = "SecureString"
  value       = aws_db_instance.database.address
  overwrite   = true

  tags = {
    Environment = var.db_env.names.full
  }
}
