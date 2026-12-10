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

namespace TencentCloud.Lcic.V20220817.Models
{
    using System.Collections.Generic;

    public class GetRoomEventRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The room ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoomId")]
        public ulong? RoomId{ get; set; }

        /// <summary>
        /// The application ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkAppId")]
        public ulong? SdkAppId{ get; set; }

        /// <summary>
        /// The starting page. Pagination starts from 1. This parameter is valid only if `keyword` is empty.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Page")]
        public ulong? Page{ get; set; }

        /// <summary>
        /// The maximum number of records (up to 200) per page. This parameter is valid only if `keyword` is empty.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// The type of events to query. Valid values:
        /// `RoomStart`: The class started.
        /// `RoomEnd`: The class ended.
        /// `MemberJoin`: A user joined.
        /// `MemberQuit`: A user left.
        /// `RecordFinish`: Recording is finished.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keyword")]
        public string Keyword{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RoomId", this.RoomId);
            this.SetParamSimple(map, prefix + "SdkAppId", this.SdkAppId);
            this.SetParamSimple(map, prefix + "Page", this.Page);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Keyword", this.Keyword);
        }
    }
}

