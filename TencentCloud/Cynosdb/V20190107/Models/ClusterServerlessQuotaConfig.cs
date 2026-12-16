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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class ClusterServerlessQuotaConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Instance type.</p><p>Valid values:</p><ul><li>rw: read/write</li><li>ro: read-only</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// <p>Serverless elastic CCU upper limit of the instance.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxCcu")]
        public float? MaxCcu{ get; set; }

        /// <summary>
        /// <p>Serverless elastic status of the instance.</p><p>Valid values:</p><ul><li>opening: enabling</li><li>opened: enabled</li><li>closing: disabling</li><li>closed: disabled</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "MaxCcu", this.MaxCcu);
            this.SetParamSimple(map, prefix + "Status", this.Status);
        }
    }
}

