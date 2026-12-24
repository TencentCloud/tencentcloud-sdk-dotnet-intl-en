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

namespace TencentCloud.Ocr.V20181119.Models
{
    using System.Collections.Generic;

    public class MainlandTravelPermitBackInfos : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// String ID Type, e.g., Mainland Travel Permit for Taiwan Residents, Mainland Travel Permit for Hong Kong and Macao Residents
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Chinese Name on the back side of the card
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// ID Number on the back side of the card
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IDNumber")]
        public string IDNumber{ get; set; }

        /// <summary>
        /// Previous Permit Number
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HistoryNumber")]
        public string HistoryNumber{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "IDNumber", this.IDNumber);
            this.SetParamSimple(map, prefix + "HistoryNumber", this.HistoryNumber);
        }
    }
}

