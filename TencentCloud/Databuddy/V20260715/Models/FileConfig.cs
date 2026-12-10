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

    public class FileConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Advanced execution parameters for variable substitution, in the format of map-json String,String.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Params")]
        public string Params{ get; set; }

        /// <summary>
        /// <p>Execution resource ID, which is the ResourceId returned by the ListComputeResources API.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// <p>Default catalog.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultCatalog")]
        public string DefaultCatalog{ get; set; }

        /// <summary>
        /// <p>Default schema.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultSchema")]
        public string DefaultSchema{ get; set; }

        /// <summary>
        /// <p>Advanced configuration, in the format of a JSON string.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvanceConfig")]
        public string AdvanceConfig{ get; set; }

        /// <summary>
        /// <p>Extended parameters, in the format of a JSON string.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraParams")]
        public string ExtraParams{ get; set; }

        /// <summary>
        /// <p>Notebook interactive widget definition, in the format of a JSON string.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Widgets")]
        public string Widgets{ get; set; }

        /// <summary>
        /// <p>Output configuration of each cell. This parameter is returned only in the Get response and is ignored in the request.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputConf")]
        public FileOutputConf[] OutputConf{ get; set; }

        /// <summary>
        /// <p>SQL script syntax marker.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SqlSyntax")]
        public string SqlSyntax{ get; set; }

        /// <summary>
        /// <p>Platform cluster id.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>Source type of the default Catalog, used to distinguish which Catalog system the default Catalog belongs to. This parameter is optional. Maximum length: 32. Valid values: METALAKE - TC Catalog (metadata lake Catalog); SETATS - Setats Catalog. If the value is empty/invalid, the backend will fall back to METALAKE.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultCatalogSource")]
        public string DefaultCatalogSource{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Params", this.Params);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "DefaultCatalog", this.DefaultCatalog);
            this.SetParamSimple(map, prefix + "DefaultSchema", this.DefaultSchema);
            this.SetParamSimple(map, prefix + "AdvanceConfig", this.AdvanceConfig);
            this.SetParamSimple(map, prefix + "ExtraParams", this.ExtraParams);
            this.SetParamSimple(map, prefix + "Widgets", this.Widgets);
            this.SetParamArrayObj(map, prefix + "OutputConf.", this.OutputConf);
            this.SetParamSimple(map, prefix + "SqlSyntax", this.SqlSyntax);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "DefaultCatalogSource", this.DefaultCatalogSource);
        }
    }
}

