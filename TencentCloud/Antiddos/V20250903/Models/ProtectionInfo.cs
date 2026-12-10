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

namespace TencentCloud.Antiddos.V20250903.Models
{
    using System.Collections.Generic;

    public class ProtectionInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>ID of the protection instance.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtectionId")]
        public string ProtectionId{ get; set; }

        /// <summary>
        /// <p>Name of the protection instance.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Protection level of the protection instance.</p><p>Valid values:</p><ul><li>advanced: Advanced protection;</li><li>ultimate: Ultimate protection.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtectionLevel")]
        public string ProtectionLevel{ get; set; }

        /// <summary>
        /// <p>Status of the protection instance.</p><p>Valid values:</p><ul><li>protecting: Protecting;</li><li>processing: Processing;</li><li>disabling: Disabling;</li><li>disabled: Disabled.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>List of resource tags.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public TagInfo[] Tags{ get; set; }

        /// <summary>
        /// <p>Number of protected resources in the protection instance.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceCount")]
        public long? ResourceCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProtectionId", this.ProtectionId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "ProtectionLevel", this.ProtectionLevel);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "ResourceCount", this.ResourceCount);
        }
    }
}

