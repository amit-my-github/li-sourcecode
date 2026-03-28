module "lb_listener_fe_batch_api_9100" {
  source = "../../modules/lb/application/listener/type/forward"
  listener = {
    target_group_arn  = module.tg_fe_batch_api_9100.target_group_arn
    load_balancer_arn = var.instance.alb.arn
    port              = 9100
    protocol          = "HTTP"
  }
}

module "lb_listener_fe_wcfhostservice_9901" {
  source = "../../modules/lb/application/listener/type/forward"
  listener = {
    target_group_arn  = module.lb_fe_batch_services_9901.target_group_arn
    load_balancer_arn = var.instance.alb.arn
    port              = 9901
    protocol          = "HTTP"
  }
}

module "nlb_listener_fe_batch_services_9900" {
  source = "../../modules/lb/network/listener"

  listener = {
    target_group_arn  = module.nlb_services_9900.target_group_arn
    load_balancer_arn = var.instance.nlb.arn
    port              = 9900
    protocol          = "TCP"
  }

}
