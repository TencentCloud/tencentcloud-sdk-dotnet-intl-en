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

namespace TencentCloud.Tiw.V20190919.Models
{
    using System.Collections.Generic;

    public class RoomUsageDataItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Start date in the format of YYYY-MM-DD.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Time")]
        public string Time{ get; set; }

        /// <summary>
        /// SdkAppId of the whiteboard application.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkAppId")]
        public long? SdkAppId{ get; set; }

        /// <summary>
        /// Subproduct usage information, which is consistent with the corresponding request parameters.
        /// - sp_tiw_board: The duration of use of whiteboards.
        /// - sp_tiw_ric: The duration of real-time recording.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubProduct")]
        public string SubProduct{ get; set; }

        /// <summary>
        /// Usage values.
        /// - The unit of sp_tiw_board and sp_tiw_ric is minutes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public float? Value{ get; set; }

        /// <summary>
        /// Interactive whiteboard room ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoomID")]
        public ulong? RoomID{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Time", this.Time);
            this.SetParamSimple(map, prefix + "SdkAppId", this.SdkAppId);
            this.SetParamSimple(map, prefix + "SubProduct", this.SubProduct);
            this.SetParamSimple(map, prefix + "Value", this.Value);
            this.SetParamSimple(map, prefix + "RoomID", this.RoomID);
        }
    }
}

