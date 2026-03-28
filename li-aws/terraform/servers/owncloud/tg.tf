# LB
resource "aws_lb_target_group_attachment" "lb_tg_attachment" {
  count            = var.instance.count
  target_group_arn = var.instance.target_group_arn
  target_id        = element(split(",", join(",", aws_instance.owncloud.*.id)), count.index)
  port             = 80
}
