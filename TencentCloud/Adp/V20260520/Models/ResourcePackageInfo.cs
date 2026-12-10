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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class ResourcePackageInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Package type</p><p>Enumeration values:</p><ul><li>1: Free edition</li><li>2: Pro edition</li><li>3: Enterprise edition</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PackageType")]
        public ulong? PackageType{ get; set; }

        /// <summary>
        /// <p>Total resource package quantity</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceTotal")]
        public long? ResourceTotal{ get; set; }

        /// <summary>
        /// <p>Resource package usage</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceUsage")]
        public float? ResourceUsage{ get; set; }

        /// <summary>
        /// <p>Knowledge base capacity.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KnowledgeCapacity")]
        public float? KnowledgeCapacity{ get; set; }

        /// <summary>
        /// <p>Knowledge base amount</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KnowledgeUsage")]
        public float? KnowledgeUsage{ get; set; }

        /// <summary>
        /// <p>Resource pack status</p><p>Enumeration values:</p><ul><li>1: Normal</li><li>3: Expired</li><li>4: About to expire</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceStatus")]
        public ulong? ResourceStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PackageType", this.PackageType);
            this.SetParamSimple(map, prefix + "ResourceTotal", this.ResourceTotal);
            this.SetParamSimple(map, prefix + "ResourceUsage", this.ResourceUsage);
            this.SetParamSimple(map, prefix + "KnowledgeCapacity", this.KnowledgeCapacity);
            this.SetParamSimple(map, prefix + "KnowledgeUsage", this.KnowledgeUsage);
            this.SetParamSimple(map, prefix + "ResourceStatus", this.ResourceStatus);
        }
    }
}

