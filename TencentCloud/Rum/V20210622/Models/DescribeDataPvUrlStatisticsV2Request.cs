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

namespace TencentCloud.Rum.V20210622.Models
{
    using System.Collections.Generic;

    public class DescribeDataPvUrlStatisticsV2Request : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Start time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public long? StartTime{ get; set; }

        /// <summary>
        /// allcount: performance view. day: 14-day data. vp: performance. ckuv: UV. ckpv: PV. condition: condition list. nettype/version/platform/isp/region/device/browser/ext1/ext2/ext3/ret/status/from/url/env/: network platform view, version view, device view, ISP view, region view, browser view, ext1 view, and so on.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// End time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public long? EndTime{ get; set; }

        /// <summary>
        /// Project ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public long? ID{ get; set; }

        /// <summary>
        /// Custom parameter 2.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtSecond")]
        public string ExtSecond{ get; set; }

        /// <summary>
        /// Browser engine.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Engine")]
        public string Engine{ get; set; }

        /// <summary>
        /// Internet service provider.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Isp")]
        public string Isp{ get; set; }

        /// <summary>
        /// Source page.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("From")]
        public string From{ get; set; }

        /// <summary>
        /// Log level.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public string Level{ get; set; }

        /// <summary>
        /// Brand.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Brand")]
        public string Brand{ get; set; }

        /// <summary>
        /// Region.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Area")]
        public string Area{ get; set; }

        /// <summary>
        /// Version.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionNum")]
        public string VersionNum{ get; set; }

        /// <summary>
        /// Platform.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Platform")]
        public string Platform{ get; set; }

        /// <summary>
        /// Custom parameter 3.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtThird")]
        public string ExtThird{ get; set; }

        /// <summary>
        /// Custom parameter 1.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtFirst")]
        public string ExtFirst{ get; set; }

        /// <summary>
        /// Network type (1, 2, 3, 4, 5, or 100). 1 indicates Wi-Fi. 2 indicates 2G. 3 indicates 3G. 4 indicates 4G. 5 indicates 5G. 6 indicates 6G. 100 indicates unknown.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetType")]
        public string NetType{ get; set; }

        /// <summary>
        /// Model.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Device")]
        public string Device{ get; set; }

        /// <summary>
        /// Indicates whether to query global data. 1 indicates global. 0 indicates not global. This is empty by default, which means to query all data.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAbroad")]
        public string IsAbroad{ get; set; }

        /// <summary>
        /// Operating system.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Os")]
        public string Os{ get; set; }

        /// <summary>
        /// Browser.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Browser")]
        public string Browser{ get; set; }

        /// <summary>
        /// Environment.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Env")]
        public string Env{ get; set; }

        /// <summary>
        /// Parameter value enumeration for group by. 1: 1 minute. 2: 5 minutes. 3: 30 minutes. 4: 1 hour.
        ///  5:1d
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupByType")]
        public long? GroupByType{ get; set; }

        /// <summary>
        /// 1: Queries Zhiyan.
        /// 0: Uses the old logic, which is removed. Do not use this value.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsNewData")]
        public long? IsNewData{ get; set; }

        /// <summary>
        /// Custom parameter 4.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtFourth")]
        public string ExtFourth{ get; set; }

        /// <summary>
        /// Custom parameter 5.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtFifth")]
        public string ExtFifth{ get; set; }

        /// <summary>
        /// Custom parameter 6.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtSixth")]
        public string ExtSixth{ get; set; }

        /// <summary>
        /// Custom parameter 7.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtSeventh")]
        public string ExtSeventh{ get; set; }

        /// <summary>
        /// Custom parameter 8.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtEighth")]
        public string ExtEighth{ get; set; }

        /// <summary>
        /// Custom parameter 9.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtNinth")]
        public string ExtNinth{ get; set; }

        /// <summary>
        /// Custom parameter 10.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtTenth")]
        public string ExtTenth{ get; set; }

        /// <summary>
        /// Time period.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Granularity")]
        public string Granularity{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "ExtSecond", this.ExtSecond);
            this.SetParamSimple(map, prefix + "Engine", this.Engine);
            this.SetParamSimple(map, prefix + "Isp", this.Isp);
            this.SetParamSimple(map, prefix + "From", this.From);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "Brand", this.Brand);
            this.SetParamSimple(map, prefix + "Area", this.Area);
            this.SetParamSimple(map, prefix + "VersionNum", this.VersionNum);
            this.SetParamSimple(map, prefix + "Platform", this.Platform);
            this.SetParamSimple(map, prefix + "ExtThird", this.ExtThird);
            this.SetParamSimple(map, prefix + "ExtFirst", this.ExtFirst);
            this.SetParamSimple(map, prefix + "NetType", this.NetType);
            this.SetParamSimple(map, prefix + "Device", this.Device);
            this.SetParamSimple(map, prefix + "IsAbroad", this.IsAbroad);
            this.SetParamSimple(map, prefix + "Os", this.Os);
            this.SetParamSimple(map, prefix + "Browser", this.Browser);
            this.SetParamSimple(map, prefix + "Env", this.Env);
            this.SetParamSimple(map, prefix + "GroupByType", this.GroupByType);
            this.SetParamSimple(map, prefix + "IsNewData", this.IsNewData);
            this.SetParamSimple(map, prefix + "ExtFourth", this.ExtFourth);
            this.SetParamSimple(map, prefix + "ExtFifth", this.ExtFifth);
            this.SetParamSimple(map, prefix + "ExtSixth", this.ExtSixth);
            this.SetParamSimple(map, prefix + "ExtSeventh", this.ExtSeventh);
            this.SetParamSimple(map, prefix + "ExtEighth", this.ExtEighth);
            this.SetParamSimple(map, prefix + "ExtNinth", this.ExtNinth);
            this.SetParamSimple(map, prefix + "ExtTenth", this.ExtTenth);
            this.SetParamSimple(map, prefix + "Granularity", this.Granularity);
        }
    }
}

