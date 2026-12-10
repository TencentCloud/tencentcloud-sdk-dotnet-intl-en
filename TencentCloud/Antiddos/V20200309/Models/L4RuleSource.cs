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

namespace TencentCloud.Antiddos.V20200309.Models
{
    using System.Collections.Generic;

    public class L4RuleSource : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// IP or domain name for forwarding.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }

        /// <summary>
        /// Weight. Value range: [0,100].
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Weight")]
        public ulong? Weight{ get; set; }

        /// <summary>
        /// 8000
        /// Note: this field may return `null`, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public ulong? Port{ get; set; }

        /// <summary>
        /// Secondary origin server. `1`: secondary origin server; `0`: general origin server.
        /// Note: This field may return `null`, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Backup")]
        public ulong? Backup{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "Weight", this.Weight);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "Backup", this.Backup);
        }
    }
}

