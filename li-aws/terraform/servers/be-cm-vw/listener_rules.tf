resource "aws_lb_listener_rule" "contentviewer_host_header" {
  count        = var.instance.count
  listener_arn = var.instance.listener_https.arn
  priority     = "5${count.index + 1}"

  action {
    type             = "forward"
    target_group_arn = module.tg_be_vw_server[count.index].target_group_arn
  }

  condition {
    host_header {
      values = ["contentviewer${count.index + 1}.${var.instance.env.domains.public}"]
    }
  }
}
