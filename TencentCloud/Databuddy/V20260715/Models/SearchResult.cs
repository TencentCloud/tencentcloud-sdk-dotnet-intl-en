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

    public class SearchResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Asset full name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FullName")]
        public string FullName{ get; set; }

        /// <summary>
        /// <p>Asset global ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetGuid")]
        public string AssetGuid{ get; set; }

        /// <summary>
        /// <p>Unique ID under each asset type</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetId")]
        public string AssetId{ get; set; }

        /// <summary>
        /// <p>Asset name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetName")]
        public string AssetName{ get; set; }

        /// <summary>
        /// <p>Asset type. See EntityType returned by ListEntityTypeMetas</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetType")]
        public string AssetType{ get; set; }

        /// <summary>
        /// <p>User activity</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserActivityInfo")]
        public UserActivityInfo UserActivityInfo{ get; set; }

        /// <summary>
        /// <p>Popularity. Valid values: 1, 2, 3, and 4</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Popularity")]
        public string Popularity{ get; set; }

        /// <summary>
        /// <p>Asset tag</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public TagInfo[] Tags{ get; set; }

        /// <summary>
        /// <p>Owner</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Owner")]
        public Owner Owner{ get; set; }

        /// <summary>
        /// <p>Last updated time, in milliseconds timestamp</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifiedTime")]
        public string ModifiedTime{ get; set; }

        /// <summary>
        /// <p>Description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Comment")]
        public string Comment{ get; set; }

        /// <summary>
        /// <p>Workspace ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>Workspace folder path (deprecated)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceFolderPath")]
        public string WorkspaceFolderPath{ get; set; }

        /// <summary>
        /// <p>Highlight (deprecated)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Highlighting")]
        public Highlighting[] Highlighting{ get; set; }

        /// <summary>
        /// <p>Extended information of various assets</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Properties")]
        public KVPair[] Properties{ get; set; }

        /// <summary>
        /// <p>Workspace folder path</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspacePath")]
        public string WorkspacePath{ get; set; }

        /// <summary>
        /// <p>Field information</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FieldInfo")]
        public FieldInfo[] FieldInfo{ get; set; }

        /// <summary>
        /// <p>Deprecated</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SignalLevel")]
        public string SignalLevel{ get; set; }

        /// <summary>
        /// <p>Popularity</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PopularityQuantity")]
        public string PopularityQuantity{ get; set; }

        /// <summary>
        /// <p>Highlight</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighlightingInfo")]
        public HighlightingInfo HighlightingInfo{ get; set; }

        /// <summary>
        /// <p>List of field labels. It returns the label information of all fields under the asset for displaying field-level labels. Each item contains LabelId, LabelName, LabelType, FieldName, and FieldType.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FieldTags")]
        public FieldTagInfo[] FieldTags{ get; set; }

        /// <summary>
        /// <p>List of asset aliases. Use case: Only business assets such as metrics and semantic models support multiple aliases, while other asset types return an empty list. The frontend can display aliases after the asset name in the format of [Alias1, Alias2].</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Aliases")]
        public string[] Aliases{ get; set; }

        /// <summary>
        /// <p>Source of asset metadata. Valid values: METALAKE (professional edition tclake) / CONNECTION (analytical edition Linked Catalog) / SETATS (Setats metadata). This field is returned only for catalog assets (CATALOG/SCHEMA/TABLE/VIEW/MODEL/VOLUME/FUNCTION/TABLE_COLUMN). For non-catalog assets, this field is an empty string.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogSource")]
        public string CatalogSource{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FullName", this.FullName);
            this.SetParamSimple(map, prefix + "AssetGuid", this.AssetGuid);
            this.SetParamSimple(map, prefix + "AssetId", this.AssetId);
            this.SetParamSimple(map, prefix + "AssetName", this.AssetName);
            this.SetParamSimple(map, prefix + "AssetType", this.AssetType);
            this.SetParamObj(map, prefix + "UserActivityInfo.", this.UserActivityInfo);
            this.SetParamSimple(map, prefix + "Popularity", this.Popularity);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamObj(map, prefix + "Owner.", this.Owner);
            this.SetParamSimple(map, prefix + "ModifiedTime", this.ModifiedTime);
            this.SetParamSimple(map, prefix + "Comment", this.Comment);
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "WorkspaceFolderPath", this.WorkspaceFolderPath);
            this.SetParamArrayObj(map, prefix + "Highlighting.", this.Highlighting);
            this.SetParamArrayObj(map, prefix + "Properties.", this.Properties);
            this.SetParamSimple(map, prefix + "WorkspacePath", this.WorkspacePath);
            this.SetParamArrayObj(map, prefix + "FieldInfo.", this.FieldInfo);
            this.SetParamSimple(map, prefix + "SignalLevel", this.SignalLevel);
            this.SetParamSimple(map, prefix + "PopularityQuantity", this.PopularityQuantity);
            this.SetParamObj(map, prefix + "HighlightingInfo.", this.HighlightingInfo);
            this.SetParamArrayObj(map, prefix + "FieldTags.", this.FieldTags);
            this.SetParamArraySimple(map, prefix + "Aliases.", this.Aliases);
            this.SetParamSimple(map, prefix + "CatalogSource", this.CatalogSource);
        }
    }
}

