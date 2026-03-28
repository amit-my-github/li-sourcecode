# FE_CMS
# INSTANCE
resource "aws_instance" "ping_federate" {

  count                       = var.instance.count
  ami                         = var.instance.ping_federate.ami
  instance_type               = var.instance.ping_federate.instance_type
  subnet_id                   = var.instance.env.subnets.dmz[count.index]
  key_name                    = "bastion-${var.instance.env.names.single}"
  iam_instance_profile        = "LI-PING-FEDERATE-${upper(var.instance.env.names.short)}"
  vpc_security_group_ids      = var.instance.vpc_security_group_ids
  associate_public_ip_address = false

  root_block_device {
    delete_on_termination = var.instance.ping_federate.delete_on_termination
    encrypted             = true
    volume_type           = "gp3"
  }

  tags = merge(var.instance.pf_tags,
    {
      build_env              = var.instance.env.names.single
      aws_env                = var.instance.env.names.short
      Environment            = var.instance.env.names.full
      li                     = "ping_federate"
      li_ping_federate       = var.instance.env.names.single
      Name                   = upper("${var.instance.ping_federate.hostname}${count.index + 1}")
      OS                     = "linux"
      li_hostname            = "${var.instance.li_hostname}-${var.instance.env.names.single}0${count.index + 1}"
      ec2_service_monitoring = "NS_PFS"
    }
  )
}

resource "null_resource" "ping_federate" {
  count = var.instance.count

  depends_on = [
    aws_ebs_volume.data
  ]

  triggers = {
    cluster_instance_ids = join(",", aws_instance.ping_federate.*.id)
  }

  provisioner "local-exec" {
    command = "ansible-playbook ../../ansible/configure_ping_federate.yml --limit=tag_Name_${var.instance.hostname}${count.index + 1}"
    # for debug set on_failure
    on_failure = continue
  }

}

# INTERNAL DOMAIN (LB)
resource "aws_route53_record" "ping_federate" {
  count   = var.instance.count
  zone_id = var.instance.dns_zones.private
  name    = "${var.instance.li_hostname}-${var.instance.env.names.single}0${count.index + 1}.${var.instance.env.domains.private}"
  type    = "A"
  ttl     = "300"
  records = [aws_instance.ping_federate[count.index].private_ip]

}

