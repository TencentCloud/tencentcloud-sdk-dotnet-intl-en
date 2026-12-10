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

    public class SearchAssetRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Workspace ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>Maximum number of results. Default value: 30. Optional value range: 30–50.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxResults")]
        public long? MaxResults{ get; set; }

        /// <summary>
        /// <p>Keyword</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keyword")]
        public string Keyword{ get; set; }

        /// <summary>
        /// <p>List of asset types. For the types, see the response of ListEntityTypeMetas.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetTypes")]
        public string[] AssetTypes{ get; set; }

        /// <summary>
        /// <p>Pagination token. Set it to the NextPageToken returned on the previous page.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageToken")]
        public string PageToken{ get; set; }

        /// <summary>
        /// <p>Search by asset owner.</p><ul><li>my: assets I own (when "my" is included, other uin values do not take effect)</li><li>uin: specified user uin</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Owner")]
        public string[] Owner{ get; set; }

        /// <summary>
        /// <p>Tag IDs</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagIds")]
        public long?[] TagIds{ get; set; }

        /// <summary>
        /// <p>Tag value IDs</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagValueIds")]
        public long?[] TagValueIds{ get; set; }

        /// <summary>
        /// <p>Update time, a 13-digit timestamp.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifiedTime")]
        public string ModifiedTime{ get; set; }

        /// <summary>
        /// <p>List of data catalogs</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogNames")]
        public string[] CatalogNames{ get; set; }

        /// <summary>
        /// <p>Workspace path filter (for non-catalog assets)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspacePaths")]
        public string[] WorkspacePaths{ get; set; }

        /// <summary>
        /// <p>Whether to enable hybrid search.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableHybridSearch")]
        public bool? EnableHybridSearch{ get; set; }

        /// <summary>
        /// <p>List of field tag IDs (optional). Use case: Search for assets (tables) by tags on fields, and return assets that contain the field tags. Difference from TagIds: TagIds filters by table-level tags, while FieldTagIds filters by field-level tags. Specification: An int64 array, with a maximum of 20 tag IDs for filtering at the same time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FieldTagIds")]
        public long?[] FieldTagIds{ get; set; }

        /// <summary>
        /// <p>Sorting. If this parameter is empty, results are sorted by relevance in descending order by default.</p><p>Name:<br>PopularityQuantity: Popularity</p><p>Direction:<br>Desc: Descending order<br>Asc: Ascending order</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderBys")]
        public OrderBy[] OrderBys{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "MaxResults", this.MaxResults);
            this.SetParamSimple(map, prefix + "Keyword", this.Keyword);
            this.SetParamArraySimple(map, prefix + "AssetTypes.", this.AssetTypes);
            this.SetParamSimple(map, prefix + "PageToken", this.PageToken);
            this.SetParamArraySimple(map, prefix + "Owner.", this.Owner);
            this.SetParamArraySimple(map, prefix + "TagIds.", this.TagIds);
            this.SetParamArraySimple(map, prefix + "TagValueIds.", this.TagValueIds);
            this.SetParamSimple(map, prefix + "ModifiedTime", this.ModifiedTime);
            this.SetParamArraySimple(map, prefix + "CatalogNames.", this.CatalogNames);
            this.SetParamArraySimple(map, prefix + "WorkspacePaths.", this.WorkspacePaths);
            this.SetParamSimple(map, prefix + "EnableHybridSearch", this.EnableHybridSearch);
            this.SetParamArraySimple(map, prefix + "FieldTagIds.", this.FieldTagIds);
            this.SetParamArrayObj(map, prefix + "OrderBys.", this.OrderBys);
        }
    }
}

