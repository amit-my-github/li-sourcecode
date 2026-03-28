# USERNAME AND PASSWORD
data "aws_ssm_parameter" "rabbitmq_user" {
  name = "/${var.mq.env.short}/users/fe/rabbitmq/name"
}
data "aws_ssm_parameter" "rabbitmq_user_password" {
  name = "/${var.mq.env.short}/users/fe/rabbitmq/password"
}

resource "aws_mq_broker" "mq_broker" {
  engine_type = "RabbitMQ"

  apply_immediately       = var.mq.rabbit_mq.apply_immediately
  authentication_strategy = var.mq.rabbit_mq.authentication_strategy
  broker_name             = var.mq.rabbit_mq.broker_name
  deployment_mode         = var.mq.rabbit_mq.deployment_mode
  engine_version          = var.mq.rabbit_mq.engine_version
  host_instance_type      = var.mq.rabbit_mq.host_instance_type
  security_groups         = var.mq.security_groups
  storage_type            = var.mq.rabbit_mq.storage_type
  subnet_ids              = var.mq.subnet_ids

  user {
    username = data.aws_ssm_parameter.rabbitmq_user.value
    password = data.aws_ssm_parameter.rabbitmq_user_password.value
  }

  tags = {
    Environment = var.mq.env.full
  }
}

# STORE ENDPOINT
resource "aws_ssm_parameter" "ssm_parameter" {
  name        = "/${var.mq.env.short}/endpoints/fe/rabbitmq"
  description = "RabbitMQ Endpoint"
  type        = "SecureString"
  value       = replace(aws_mq_broker.mq_broker.instances.0.endpoints[0], "amqps://", "")

  tags = {
    Environment = var.mq.env.full
  }
}

