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

    public class IpBlockData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Status (Blocked: Blocked; UnBlocking: Unblocking; UnBlockFailed: Unblock failed)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// Resource IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ip")]
        public string Ip{ get; set; }

        /// <summary>
        /// Blocking Time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BlockTime")]
        public string BlockTime{ get; set; }

        /// <summary>
        /// Unblock Time (Estimated Unblock Time)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnBlockTime")]
        public string UnBlockTime{ get; set; }

        /// <summary>
        /// Unblock type (user: self-service unblocking; auto: automatic unblocking; update: upgrade unblocking; bind: Anti-DDoS Pro binding unblocking)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActionType")]
        public string ActionType{ get; set; }

        /// <summary>
        /// Anti-DDoS flag, 0: non-Anti-DDoS, 1: Anti-DDoS
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtectFlag")]
        public ulong? ProtectFlag{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Ip", this.Ip);
            this.SetParamSimple(map, prefix + "BlockTime", this.BlockTime);
            this.SetParamSimple(map, prefix + "UnBlockTime", this.UnBlockTime);
            this.SetParamSimple(map, prefix + "ActionType", this.ActionType);
            this.SetParamSimple(map, prefix + "ProtectFlag", this.ProtectFlag);
        }
    }
}

