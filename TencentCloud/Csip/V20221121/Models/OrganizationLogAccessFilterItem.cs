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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class OrganizationLogAccessFilterItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Filter field. Multiple filter conditions are in an AND relationship. Common is in an OR relationship among Uin, NickName, and MemberId.</p>
        /// Valid values:
        /// Common: searches Uin, NickName, and MemberId simultaneously.
        /// Uin: root account UIN.
        /// NickName: account nickname.
        /// MemberId: member ID.
        /// AppId:AppId
        /// NodeName: department name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Filter value.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Values")]
        public string[] Values{ get; set; }

        /// <summary>
        /// <p>Comparison method.</p>
        /// Valid values:
        /// 1: Equal to.
        /// 6: Not equal to.
        /// 7: In list.
        /// 8: Not in list.
        /// 9: Fuzzy match.
        /// 13: Non-fuzzy match.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperatorType")]
        public long? OperatorType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamArraySimple(map, prefix + "Values.", this.Values);
            this.SetParamSimple(map, prefix + "OperatorType", this.OperatorType);
        }
    }
}

