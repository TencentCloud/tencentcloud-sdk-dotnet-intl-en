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

namespace TencentCloud.Cfs.V20190719.Models
{
    using System.Collections.Generic;

    public class AvailableType : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Protocol and sale details</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocols")]
        public AvailableProtoStatus[] Protocols{ get; set; }

        /// <summary>
        /// <p>Storage type. In the response, SD indicates Standard storage, HP indicates High-Performance storage, TB indicates Standard Turbo storage, and TP indicates High-Performance Turbo storage.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>Whether prepaid is supported. In the response, true indicates supported, and false indicates not supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Prepayment")]
        public bool? Prepayment{ get; set; }

        /// <summary>
        /// <p>File system version.</p><p>Valid values:</p><ul><li>v1.5: General series</li><li>v3.1: General series (enhanced)</li><li>v4.0: Turbo series</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public string Version{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Protocols.", this.Protocols);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Prepayment", this.Prepayment);
            this.SetParamSimple(map, prefix + "Version", this.Version);
        }
    }
}

