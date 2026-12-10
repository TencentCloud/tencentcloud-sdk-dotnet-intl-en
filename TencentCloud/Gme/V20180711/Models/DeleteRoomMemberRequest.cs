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

namespace TencentCloud.Gme.V20180711.Models
{
    using System.Collections.Generic;

    public class DeleteRoomMemberRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// ID of the target room
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoomId")]
        public string RoomId{ get; set; }

        /// <summary>
        /// Operation type. `1`: Delete a room; `2`: Remove members
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeleteType")]
        public ulong? DeleteType{ get; set; }

        /// <summary>
        /// Application ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BizId")]
        public ulong? BizId{ get; set; }

        /// <summary>
        /// List of the members to remove
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uids")]
        public string[] Uids{ get; set; }

        /// <summary>
        /// List of users to exclude (string type)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrUids")]
        public string[] StrUids{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RoomId", this.RoomId);
            this.SetParamSimple(map, prefix + "DeleteType", this.DeleteType);
            this.SetParamSimple(map, prefix + "BizId", this.BizId);
            this.SetParamArraySimple(map, prefix + "Uids.", this.Uids);
            this.SetParamArraySimple(map, prefix + "StrUids.", this.StrUids);
        }
    }
}

