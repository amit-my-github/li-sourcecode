# CREATE DB SUBNET GROUP
resource "aws_db_subnet_group" "sn_mssql" {
  name        = var.database.subnet.name
  description = "RDS subnet group"
  subnet_ids  = var.db_env.db_subnets
  tags = {
    Name        = var.database.subnet.name
    Environment = var.db_env.names.full
  }
}
