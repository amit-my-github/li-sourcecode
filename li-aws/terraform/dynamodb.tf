# DYNAMODB
module "dynamodb" {
  source      = "../modules/dynamodb"
  dynamodb    = var.env.ping_federate.dynamodb
  environment = var.env.names.full
}
