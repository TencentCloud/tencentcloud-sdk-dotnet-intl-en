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

namespace TencentCloud.Cfw.V20190904.Models
{
    using System.Collections.Generic;

    public class TLogInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Compromised servers
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutNum")]
        public long? OutNum{ get; set; }

        /// <summary>
        /// Unhandled alerts
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HandleNum")]
        public long? HandleNum{ get; set; }

        /// <summary>
        /// Vulnerability attacks
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulNum")]
        public long? VulNum{ get; set; }

        /// <summary>
        /// Detected networks
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkNum")]
        public long? NetworkNum{ get; set; }

        /// <summary>
        /// Blocklist
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BanNum")]
        public long? BanNum{ get; set; }

        /// <summary>
        /// Brute force attacks
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BruteForceNum")]
        public long? BruteForceNum{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OutNum", this.OutNum);
            this.SetParamSimple(map, prefix + "HandleNum", this.HandleNum);
            this.SetParamSimple(map, prefix + "VulNum", this.VulNum);
            this.SetParamSimple(map, prefix + "NetworkNum", this.NetworkNum);
            this.SetParamSimple(map, prefix + "BanNum", this.BanNum);
            this.SetParamSimple(map, prefix + "BruteForceNum", this.BruteForceNum);
        }
    }
}

