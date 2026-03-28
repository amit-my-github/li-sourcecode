module "tg_be_idx_server" {
  count  = var.instance.count
  source = "../../modules/lb/application/target_group"
  target_group = {
    vpc_id               = var.instance.env.vpc_id
    name                 = upper("TG-BE-IDX-${var.instance.env.names.single}0${count.index + 1}")
    port                 = 8181
    protocol             = "HTTP"
    deregistration_delay = "3"

    health_check_port     = 8181
    health_check_path     = "/content/manager/health.txt"
    health_check_protocol = "HTTP"
    health_check_matcher  = "200"
    health_check_interval = 10
    health_check_timeout  = 5

    stickiness = {
      type            = "lb_cookie"
      enabled         = true
      cookie_duration = 86400
    }

  }
}

resource "aws_lb_target_group_attachment" "tg_be_idx_server" {
  count            = var.instance.count
  target_group_arn = module.tg_be_idx_server[count.index].target_group_arn
  target_id        = element(split(",", join(",", aws_instance.be_cm_idx.*.id)), count.index)
  port             = 8181
}
