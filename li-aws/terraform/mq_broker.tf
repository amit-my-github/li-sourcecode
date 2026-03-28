module "mq_broker" {
  source = "../modules/mq/rabbitmq"

  mq = {
    rabbit_mq       = var.env.rabbit_mq
    security_groups = [module.sg_rabbit_mq.id]
    subnet_ids      = [var.env.subnets.dmz.0]
    env             = var.env.names
  }

}
