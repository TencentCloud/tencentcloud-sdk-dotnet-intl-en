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

    public class SimpleDimensionVO : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Dimension ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// <p>Dimension identifier</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Dimension label</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Label")]
        public string Label{ get; set; }

        /// <summary>
        /// <p>Dimension type: 0-common dimension, 1-time dimension, 2-dictionary dimension</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// <p>Dimension description</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Dimension field name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColName")]
        public string ColName{ get; set; }

        /// <summary>
        /// <p>Dimension parameter JSON</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TypeParam")]
        public DimensionTypeParamVO TypeParam{ get; set; }

        /// <summary>
        /// <p>Dictionary code ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DictCodeId")]
        public string DictCodeId{ get; set; }

        /// <summary>
        /// <p>Source ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceId")]
        public string SourceId{ get; set; }

        /// <summary>
        /// <p>Source table information</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public SourceVO Source{ get; set; }

        /// <summary>
        /// <p>Owner ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerId")]
        public string OwnerId{ get; set; }

        /// <summary>
        /// <p>Owner name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Owner")]
        public string Owner{ get; set; }

        /// <summary>
        /// <p>Update time (timestamp in milliseconds)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>Logical view ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogicalViewId")]
        public string LogicalViewId{ get; set; }

        /// <summary>
        /// <p>Logical view name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogicalViewName")]
        public string LogicalViewName{ get; set; }

        /// <summary>
        /// <p>Source type: 0 - data table, 1 - logical view</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceCategory")]
        public long? SourceCategory{ get; set; }

        /// <summary>
        /// <p>Indicates whether the user has query permission for this dimension.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasColumnPermission")]
        public bool? HasColumnPermission{ get; set; }

        /// <summary>
        /// All source fields associated with the dimension (for dimension display in metric details/model details). Both physical tables and logical views support multiple fields and can be mixed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceList")]
        public DimensionSourceVO[] SourceList{ get; set; }

        /// <summary>
        /// Number of associated sources (= length of SourceList; 1 for a single-source dimension)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceCount")]
        public long? SourceCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Label", this.Label);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "ColName", this.ColName);
            this.SetParamObj(map, prefix + "TypeParam.", this.TypeParam);
            this.SetParamSimple(map, prefix + "DictCodeId", this.DictCodeId);
            this.SetParamSimple(map, prefix + "SourceId", this.SourceId);
            this.SetParamObj(map, prefix + "Source.", this.Source);
            this.SetParamSimple(map, prefix + "OwnerId", this.OwnerId);
            this.SetParamSimple(map, prefix + "Owner", this.Owner);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "LogicalViewId", this.LogicalViewId);
            this.SetParamSimple(map, prefix + "LogicalViewName", this.LogicalViewName);
            this.SetParamSimple(map, prefix + "SourceCategory", this.SourceCategory);
            this.SetParamSimple(map, prefix + "HasColumnPermission", this.HasColumnPermission);
            this.SetParamArrayObj(map, prefix + "SourceList.", this.SourceList);
            this.SetParamSimple(map, prefix + "SourceCount", this.SourceCount);
        }
    }
}

