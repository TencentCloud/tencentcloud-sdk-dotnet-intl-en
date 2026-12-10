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

    public class AbnormalConnectCondition : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>SYN packet ratio threshold (percentage). 0 indicates that the check is disabled. If the SYN packet ratio in a connection exceeds the configured threshold, the connection is considered abnormal.</p><p>Valid range: [0, 100]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SynRatioThreshold")]
        public ulong? SynRatioThreshold{ get; set; }

        /// <summary>
        /// <p>SYN packet ratio threshold (percentage). 0 indicates that the check is disabled. If the SYN packet ratio in a connection exceeds the configured threshold, the connection is considered abnormal.</p><p>Valid range: [0, 65535]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SynCountThreshold")]
        public ulong? SynCountThreshold{ get; set; }

        /// <summary>
        /// <p>Connection timeout (in seconds). 0 indicates that the check is disabled. If no data is received within the configured timeout period, the connection is considered abnormal.</p><p>Valid range: [0, 65535]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectTimeout")]
        public ulong? ConnectTimeout{ get; set; }

        /// <summary>
        /// <p>Whether to enable empty connection protection. If a large number of empty connections are associated with the same client, they are considered abnormal connections.</p><p>Valid values:</p><ul><li>on: Enable</li><li>off: Disable</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmptyConnection")]
        public string EmptyConnection{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SynRatioThreshold", this.SynRatioThreshold);
            this.SetParamSimple(map, prefix + "SynCountThreshold", this.SynCountThreshold);
            this.SetParamSimple(map, prefix + "ConnectTimeout", this.ConnectTimeout);
            this.SetParamSimple(map, prefix + "EmptyConnection", this.EmptyConnection);
        }
    }
}

