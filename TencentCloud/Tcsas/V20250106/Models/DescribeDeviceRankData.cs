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

namespace TencentCloud.Tcsas.V20250106.Models
{
    using System.Collections.Generic;

    public class DescribeDeviceRankData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Number of active devices.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceNum")]
        public long? DeviceNum{ get; set; }

        /// <summary>
        /// <p>Mini program or mini game type.</p><p>Valid values:</p><ul><li>0: Mini program</li><li>1: Mini game</li><li>100: All.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPEngineType")]
        public long? MNPEngineType{ get; set; }

        /// <summary>
        /// <p>Mini program appid.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPId")]
        public string MNPId{ get; set; }

        /// <summary>
        /// <p>Mini program name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPName")]
        public string MNPName{ get; set; }

        /// <summary>
        /// <p>Rank.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rank")]
        public long? Rank{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DeviceNum", this.DeviceNum);
            this.SetParamSimple(map, prefix + "MNPEngineType", this.MNPEngineType);
            this.SetParamSimple(map, prefix + "MNPId", this.MNPId);
            this.SetParamSimple(map, prefix + "MNPName", this.MNPName);
            this.SetParamSimple(map, prefix + "Rank", this.Rank);
        }
    }
}

