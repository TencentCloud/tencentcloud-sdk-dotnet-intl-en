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

    public class AssetTagVote : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Primary key ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// Asset type. For valid values, see the AssetType definition, such as CATALOG, SCHEMA, TABLE, VIEW, MODEL, VOLUME, and FUNCTION.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PropertyType")]
        public string PropertyType{ get; set; }

        /// <summary>
        /// Asset ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PropertyId")]
        public string PropertyId{ get; set; }

        /// <summary>
        /// Tag ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelId")]
        public string LabelId{ get; set; }

        /// <summary>
        /// Tag name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelName")]
        public string LabelName{ get; set; }

        /// <summary>
        /// Tag value ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelValueId")]
        public string LabelValueId{ get; set; }

        /// <summary>
        /// Tag value.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelValue")]
        public string LabelValue{ get; set; }

        /// <summary>
        /// Creator.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Creator")]
        public string Creator{ get; set; }

        /// <summary>
        /// Modifier
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Modifier")]
        public string Modifier{ get; set; }

        /// <summary>
        /// Creation time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// Modification time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifiedTime")]
        public string ModifiedTime{ get; set; }

        /// <summary>
        /// Owner account.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerAccount")]
        public string OwnerAccount{ get; set; }

        /// <summary>
        /// Tag type. Valid values: 0=unknown, 1=governance tag, 2=custom tag, 3=attribute tag, 4=desensitization tag.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// Delete or not
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Deleted")]
        public bool? Deleted{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "PropertyType", this.PropertyType);
            this.SetParamSimple(map, prefix + "PropertyId", this.PropertyId);
            this.SetParamSimple(map, prefix + "LabelId", this.LabelId);
            this.SetParamSimple(map, prefix + "LabelName", this.LabelName);
            this.SetParamSimple(map, prefix + "LabelValueId", this.LabelValueId);
            this.SetParamSimple(map, prefix + "LabelValue", this.LabelValue);
            this.SetParamSimple(map, prefix + "Creator", this.Creator);
            this.SetParamSimple(map, prefix + "Modifier", this.Modifier);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ModifiedTime", this.ModifiedTime);
            this.SetParamSimple(map, prefix + "OwnerAccount", this.OwnerAccount);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Deleted", this.Deleted);
        }
    }
}

