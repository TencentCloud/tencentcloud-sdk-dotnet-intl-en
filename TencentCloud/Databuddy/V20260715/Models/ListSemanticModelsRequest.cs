/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class ListSemanticModelsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Workspace ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>List of model IDs. You can get the model IDs through the ListSemanticModels API.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdList")]
        public string[] IdList{ get; set; }

        /// <summary>
        /// <p>[Deprecated. Use Keyword instead.] Retained for compatibility with existing callers. If both this parameter and Keyword are passed in, Keyword takes precedence.</p><p>Keyword</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyWord")]
        public string KeyWord{ get; set; }

        /// <summary>
        /// <p>Keyword</p><p>Standard spelling, which replaces KeyWord. If both this field and KeyWord are passed in, this field takes precedence.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keyword")]
        public string Keyword{ get; set; }

        /// <summary>
        /// <p>List of owners</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerList")]
        public string[] OwnerList{ get; set; }

        /// <summary>
        /// <p>List of updaters</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateUserList")]
        public string[] UpdateUserList{ get; set; }

        /// <summary>
        /// <p>Update start time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartUpdateTime")]
        public string StartUpdateTime{ get; set; }

        /// <summary>
        /// <p>Update end time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndUpdateTime")]
        public string EndUpdateTime{ get; set; }

        /// <summary>
        /// <p>List of metadata statuses</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetadataStatusList")]
        public long?[] MetadataStatusList{ get; set; }

        /// <summary>
        /// <p>Sorting method.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderByUpdateTime")]
        public string OrderByUpdateTime{ get; set; }

        /// <summary>
        /// <p>Page number</p><p>Page number, starting from 1.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNumber")]
        public long? PageNumber{ get; set; }

        /// <summary>
        /// <p>Page size</p><p>Number of entries returned per page. Value range: [10, 200]. Default value: 10.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// <p>Filter by data source ID, associated with t_source.datasource_id (not passed in = not filtered). You can obtain it through the ListConnections API.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasourceId")]
        public string DatasourceId{ get; set; }

        /// <summary>
        /// <p>Filters semantic models that are not associated with any data source (takes effect when DatasourceId is empty and FilterNullDatasource is true).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterNullDatasource")]
        public bool? FilterNullDatasource{ get; set; }

        /// <summary>
        /// <p>Filter by catalog source. Optional. Valid values: METALAKE / SETATS (invalid values will cause InvalidParameterValue). Filters by the table_type of the semantic model's main table (main_source_id corresponds to a row in t_source), consistent with the normalization rules of SemanticModelVO.CatalogSource: SETATS only matches models whose main table is not directly connected and whose table_type = 'SETATS'; METALAKE matches models whose main table is not directly connected and whose table_type is not 'SETATS' (including existing empty or dirty table_type as a fallback). Models with a directly connected main table / without a main table (including those whose main table is a logical view) do not match any CatalogSource filter value. Not passing this parameter or passing an empty string means no filtering is applied.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogSource")]
        public string CatalogSource{ get; set; }

        /// <summary>
        /// <p>Filters only semantic models that are not associated with any business domain. Default value: false. The model tags do not match any active business domain tags. When set to true, DomainIdList is ignored (the two are mutually exclusive).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrphanOnly")]
        public bool? OrphanOnly{ get; set; }

        /// <summary>
        /// <p>List of business domain IDs, used to filter by business domain. After being passed in, the system uses the tags associated with the business domains to look up the matching set of semantic model IDs, and then queries the union of this set and the input IdList. Business domain IDs can be obtained through the ListOntologyDomains API of the wedata cloud API.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainIdList")]
        public long?[] DomainIdList{ get; set; }

        /// <summary>
        /// <p>List of multi-field sorting parameters. The order of the array indicates the sorting priority. The same Name cannot be repeated. Currently, Name only supports UpdateTime - sorting by update time. Valid values for Direction: Asc - ascending order, Desc - descending order. If both OrderBys and OrderByUpdateTime are passed in, OrderBys takes precedence.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderBys")]
        public OrderBy[] OrderBys{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamArraySimple(map, prefix + "IdList.", this.IdList);
            this.SetParamSimple(map, prefix + "KeyWord", this.KeyWord);
            this.SetParamSimple(map, prefix + "Keyword", this.Keyword);
            this.SetParamArraySimple(map, prefix + "OwnerList.", this.OwnerList);
            this.SetParamArraySimple(map, prefix + "UpdateUserList.", this.UpdateUserList);
            this.SetParamSimple(map, prefix + "StartUpdateTime", this.StartUpdateTime);
            this.SetParamSimple(map, prefix + "EndUpdateTime", this.EndUpdateTime);
            this.SetParamArraySimple(map, prefix + "MetadataStatusList.", this.MetadataStatusList);
            this.SetParamSimple(map, prefix + "OrderByUpdateTime", this.OrderByUpdateTime);
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "DatasourceId", this.DatasourceId);
            this.SetParamSimple(map, prefix + "FilterNullDatasource", this.FilterNullDatasource);
            this.SetParamSimple(map, prefix + "CatalogSource", this.CatalogSource);
            this.SetParamSimple(map, prefix + "OrphanOnly", this.OrphanOnly);
            this.SetParamArraySimple(map, prefix + "DomainIdList.", this.DomainIdList);
            this.SetParamArrayObj(map, prefix + "OrderBys.", this.OrderBys);
        }
    }
}

