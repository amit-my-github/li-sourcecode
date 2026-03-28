# MSSQL DATABASES
module "fe_ui_db" {
  source   = "../modules/mssql"
  database = var.env.databases.fe_ui_db

  db_env = {
    vpc_id                 = var.env.vpc_id
    availability_zone      = var.env.availability_zones[0]
    names                  = var.env.names
    db_subnets             = var.env.subnets.cre
    cidr_blocks            = concat(var.env.cidr_blocks.bke, var.env.cidr_blocks.cre)
    vpc_security_group_ids = [module.sg_mssql.id]
    timeouts = {
      create = "2h"
      update = "90m"
      delete = "2h"
    }
  }
}

