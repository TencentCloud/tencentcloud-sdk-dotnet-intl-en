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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class Asset : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Primary key
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }

        /// <summary>
        /// Name
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Object GUID value
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Guid")]
        public string Guid{ get; set; }

        /// <summary>
        /// Data directory
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Catalog")]
        public string Catalog{ get; set; }

        /// <summary>
        /// Description information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// Object owner
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Owner")]
        public string Owner{ get; set; }

        /// <summary>
        /// Object owner account
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerAccount")]
        public string OwnerAccount{ get; set; }

        /// <summary>
        /// Permission
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PermValues")]
        public KVPair[] PermValues{ get; set; }

        /// <summary>
        /// Additional attributes
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Params")]
        public KVPair[] Params{ get; set; }

        /// <summary>
        /// Additional business attributes
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BizParams")]
        public KVPair[] BizParams{ get; set; }

        /// <summary>
        /// Data version
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataVersion")]
        public long? DataVersion{ get; set; }

        /// <summary>
        /// Creation time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// Modification time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifiedTime")]
        public string ModifiedTime{ get; set; }

        /// <summary>
        /// Data source primary key
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasourceId")]
        public long? DatasourceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Guid", this.Guid);
            this.SetParamSimple(map, prefix + "Catalog", this.Catalog);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Owner", this.Owner);
            this.SetParamSimple(map, prefix + "OwnerAccount", this.OwnerAccount);
            this.SetParamArrayObj(map, prefix + "PermValues.", this.PermValues);
            this.SetParamArrayObj(map, prefix + "Params.", this.Params);
            this.SetParamArrayObj(map, prefix + "BizParams.", this.BizParams);
            this.SetParamSimple(map, prefix + "DataVersion", this.DataVersion);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ModifiedTime", this.ModifiedTime);
            this.SetParamSimple(map, prefix + "DatasourceId", this.DatasourceId);
        }
    }
}

