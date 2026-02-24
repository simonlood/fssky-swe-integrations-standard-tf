#creating tags and adding them to api. Tags are used in monitoring and cost management reporting

resource "azurerm_api_management_tag" "ifs_article_tag" {
  api_management_id = data.azurerm_api_management.apim.id
  name              = "swe-ifs-article"
}

resource "azurerm_api_management_api_tag" "article_api_tag" {
  api_id = azurerm_api_management_api.article_api.id
  name   = azurerm_api_management_tag.ifs_article_tag.name
}