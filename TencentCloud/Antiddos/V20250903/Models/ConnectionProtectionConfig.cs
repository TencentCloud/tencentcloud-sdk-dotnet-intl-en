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

    public class ConnectionProtectionConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Limit on the number of new connections per second from a source IP. 0 indicates no limit (disabled), and a value greater than 0 enables the limit. New connections are limited after the threshold is reached.</p><p>Value range: [0, 4294967295]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceIPNewConnectionLimit")]
        public ulong? SourceIPNewConnectionLimit{ get; set; }

        /// <summary>
        /// <p>Limit on the number of concurrent connections from a source IP. 0 indicates no limit (disabled), and a value greater than 0 enables the limit. New connections are limited after the threshold is reached.</p><p>Value range: [0, 4294967295]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceIPConcurrentConnectionLimit")]
        public ulong? SourceIPConcurrentConnectionLimit{ get; set; }

        /// <summary>
        /// <p>Limit on the number of new connections per second to a destination IP. 0 indicates no limit (disabled), and a value greater than 0 enables the limit. New connections are limited after the threshold is reached.</p><p>Value range: [0, 4294967295]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DestinationIPNewConnectionLimit")]
        public ulong? DestinationIPNewConnectionLimit{ get; set; }

        /// <summary>
        /// <p>Limit on the number of concurrent connections to a destination IP. 0 indicates no limit (disabled), and a value greater than 0 enables the limit. New connections are limited after the threshold is reached.</p><p>Value range: [0, 4294967295]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DestinationIPConcurrentConnectionLimit")]
        public ulong? DestinationIPConcurrentConnectionLimit{ get; set; }

        /// <summary>
        /// <p>Limit on abnormal connections from a source IP.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AbnormalConnectionLimit")]
        public AbnormalConnectionLimit AbnormalConnectionLimit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SourceIPNewConnectionLimit", this.SourceIPNewConnectionLimit);
            this.SetParamSimple(map, prefix + "SourceIPConcurrentConnectionLimit", this.SourceIPConcurrentConnectionLimit);
            this.SetParamSimple(map, prefix + "DestinationIPNewConnectionLimit", this.DestinationIPNewConnectionLimit);
            this.SetParamSimple(map, prefix + "DestinationIPConcurrentConnectionLimit", this.DestinationIPConcurrentConnectionLimit);
            this.SetParamObj(map, prefix + "AbnormalConnectionLimit.", this.AbnormalConnectionLimit);
        }
    }
}

