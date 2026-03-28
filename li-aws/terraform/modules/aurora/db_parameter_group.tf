# FIX MYSQLDUMP UPLOAD ISSUE.
resource "aws_db_parameter_group" "aurora_parameters" {
  name        = var.database.parameter_group_name
  family      = var.database.family
  description = "LI parameter group for ${var.db_env.names.short}"

  parameter {
    apply_method = "immediate"
    name         = "max_allowed_packet"
    value        = "16777216"
  }
}
