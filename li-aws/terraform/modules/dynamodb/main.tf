resource "aws_dynamodb_table" "dynamodb-table" {
  name           = var.dynamodb.table_name
  billing_mode   = "PROVISIONED"
  read_capacity  = 20
  write_capacity = 20
  hash_key       = var.dynamodb.hash_key
  range_key      = var.dynamodb.range_key

  dynamic "attribute" {
    for_each = var.dynamodb.attributes

    content {
      name = attribute.value.name
      type = attribute.value.type
    }
  }

  ttl {
    attribute_name = "Expires"
    enabled        = true
  }

  dynamic "global_secondary_index" {
    for_each = var.dynamodb.global_secondary_indexes

    content {
      name               = global_secondary_index.value.name
      hash_key           = global_secondary_index.value.hash_key
      range_key          = global_secondary_index.value.range_key
      read_capacity      = global_secondary_index.value.read_capacity
      write_capacity     = global_secondary_index.value.write_capacity
      projection_type    = global_secondary_index.value.projection_type
      non_key_attributes = global_secondary_index.value.non_key_attributes
    }
  }

  tags = {
    Name        = var.dynamodb.table_name
    Environment = var.environment
  }
}
