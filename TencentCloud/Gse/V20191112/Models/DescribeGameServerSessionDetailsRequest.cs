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

namespace TencentCloud.Gse.V20191112.Models
{
    using System.Collections.Generic;

    public class DescribeGameServerSessionDetailsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Alias ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AliasId")]
        public string AliasId{ get; set; }

        /// <summary>
        /// Fleet ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FleetId")]
        public string FleetId{ get; set; }

        /// <summary>
        /// Game server session ID. It should contain 1 to 48 ASCII characters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GameServerSessionId")]
        public string GameServerSessionId{ get; set; }

        /// <summary>
        /// Maximum number of entries in a single query
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// Pagination offset, which is used for querying the next page. It should contain 1 to 1024 ASCII characters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NextToken")]
        public string NextToken{ get; set; }

        /// <summary>
        /// Game server session status. Valid values: ACTIVE, ACTIVATING, TERMINATED, TERMINATING, ERROR
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusFilter")]
        public string StatusFilter{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AliasId", this.AliasId);
            this.SetParamSimple(map, prefix + "FleetId", this.FleetId);
            this.SetParamSimple(map, prefix + "GameServerSessionId", this.GameServerSessionId);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "NextToken", this.NextToken);
            this.SetParamSimple(map, prefix + "StatusFilter", this.StatusFilter);
        }
    }
}

