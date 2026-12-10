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

    public class JoinGameServerSessionBatchRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Game server session ID. It should contain 1 to 256 ASCII characters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GameServerSessionId")]
        public string GameServerSessionId{ get; set; }

        /// <summary>
        /// Player ID list. At least 1 ID and up to 25 IDs.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlayerIds")]
        public string[] PlayerIds{ get; set; }

        /// <summary>
        /// Player custom data
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlayerDataMap")]
        public PlayerDataMap PlayerDataMap{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GameServerSessionId", this.GameServerSessionId);
            this.SetParamArraySimple(map, prefix + "PlayerIds.", this.PlayerIds);
            this.SetParamObj(map, prefix + "PlayerDataMap.", this.PlayerDataMap);
        }
    }
}

