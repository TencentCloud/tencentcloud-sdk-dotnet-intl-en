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

namespace TencentCloud.Mdp.V20200527.Models
{
    using System.Collections.Generic;

    public class UsageDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Ad insertion configuration uniq_id.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UniqId")]
        public string UniqId{ get; set; }

        /// <summary>
        /// Ad insertion configuration id.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelId")]
        public string ChannelId{ get; set; }

        /// <summary>
        /// Ad insertion configuration name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelName")]
        public string ChannelName{ get; set; }

        /// <summary>
        /// Ad type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdType")]
        public string AdType{ get; set; }

        /// <summary>
        /// Number of successful ad requests.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdRequestSuccess")]
        public ulong? AdRequestSuccess{ get; set; }

        /// <summary>
        /// Number of failed ad requests.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdRequestFail")]
        public ulong? AdRequestFail{ get; set; }

        /// <summary>
        /// Number of ad exposures.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Impression")]
        public ulong? Impression{ get; set; }

        /// <summary>
        /// Number of ad playbacks started.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Start")]
        public ulong? Start{ get; set; }

        /// <summary>
        /// Ad plays at 1/4 point.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstQuarter")]
        public ulong? FirstQuarter{ get; set; }

        /// <summary>
        /// Ad plays at 1/2 point.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Midpoint")]
        public ulong? Midpoint{ get; set; }

        /// <summary>
        /// Ad plays at 3/4 point.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThirdQuarter")]
        public ulong? ThirdQuarter{ get; set; }

        /// <summary>
        /// Number of ad playbacks completed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Complete")]
        public ulong? Complete{ get; set; }

        /// <summary>
        /// Advertising tag time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdMarkerTime")]
        [System.Obsolete]
        public float? AdMarkerTime{ get; set; }

        /// <summary>
        /// Personalization replacement time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReplacedTime")]
        [System.Obsolete]
        public float? ReplacedTime{ get; set; }

        /// <summary>
        /// Fill factor for personalized ads.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MidFillRate")]
        [System.Obsolete]
        public float? MidFillRate{ get; set; }

        /// <summary>
        /// Number of pre-roll ad requests.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreReqNum")]
        [System.Obsolete]
        public ulong? PreReqNum{ get; set; }

        /// <summary>
        /// Number of pre-roll ad replacements.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreReplacedNum")]
        [System.Obsolete]
        public ulong? PreReplacedNum{ get; set; }

        /// <summary>
        /// Ad replacement rate.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreReplaceRate")]
        [System.Obsolete]
        public float? PreReplaceRate{ get; set; }

        /// <summary>
        /// Number of ad tags found in the list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ADMarkerFound")]
        public ulong? ADMarkerFound{ get; set; }

        /// <summary>
        /// Request advertising frequency from ADS
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MakeAdsRequest")]
        public ulong? MakeAdsRequest{ get; set; }

        /// <summary>
        /// Received VAST returns from ADS
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VASTResponse")]
        public ulong? VASTResponse{ get; set; }

        /// <summary>
        /// Successfully filled the ad count
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilledAvail")]
        public ulong? FilledAvail{ get; set; }

        /// <summary>
        /// The number of issues encountered during ad replacement execution
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WarningNoAd")]
        public ulong? WarningNoAd{ get; set; }

        /// <summary>
        /// The number of timeouts returned by ADS
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorAdsTimeout")]
        public ulong? ErrorAdsTimeout{ get; set; }

        /// <summary>
        /// The number of empty VAST responses returned by ADS
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmptyVASTResponse")]
        public ulong? EmptyVASTResponse{ get; set; }

        /// <summary>
        /// The number of empty VMAP responses returned by ADS
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmptyVMAPResponse")]
        public ulong? EmptyVMAPResponse{ get; set; }

        /// <summary>
        /// Date
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Date")]
        public string Date{ get; set; }

        /// <summary>
        /// Start time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// End time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UniqId", this.UniqId);
            this.SetParamSimple(map, prefix + "ChannelId", this.ChannelId);
            this.SetParamSimple(map, prefix + "ChannelName", this.ChannelName);
            this.SetParamSimple(map, prefix + "AdType", this.AdType);
            this.SetParamSimple(map, prefix + "AdRequestSuccess", this.AdRequestSuccess);
            this.SetParamSimple(map, prefix + "AdRequestFail", this.AdRequestFail);
            this.SetParamSimple(map, prefix + "Impression", this.Impression);
            this.SetParamSimple(map, prefix + "Start", this.Start);
            this.SetParamSimple(map, prefix + "FirstQuarter", this.FirstQuarter);
            this.SetParamSimple(map, prefix + "Midpoint", this.Midpoint);
            this.SetParamSimple(map, prefix + "ThirdQuarter", this.ThirdQuarter);
            this.SetParamSimple(map, prefix + "Complete", this.Complete);
            this.SetParamSimple(map, prefix + "AdMarkerTime", this.AdMarkerTime);
            this.SetParamSimple(map, prefix + "ReplacedTime", this.ReplacedTime);
            this.SetParamSimple(map, prefix + "MidFillRate", this.MidFillRate);
            this.SetParamSimple(map, prefix + "PreReqNum", this.PreReqNum);
            this.SetParamSimple(map, prefix + "PreReplacedNum", this.PreReplacedNum);
            this.SetParamSimple(map, prefix + "PreReplaceRate", this.PreReplaceRate);
            this.SetParamSimple(map, prefix + "ADMarkerFound", this.ADMarkerFound);
            this.SetParamSimple(map, prefix + "MakeAdsRequest", this.MakeAdsRequest);
            this.SetParamSimple(map, prefix + "VASTResponse", this.VASTResponse);
            this.SetParamSimple(map, prefix + "FilledAvail", this.FilledAvail);
            this.SetParamSimple(map, prefix + "WarningNoAd", this.WarningNoAd);
            this.SetParamSimple(map, prefix + "ErrorAdsTimeout", this.ErrorAdsTimeout);
            this.SetParamSimple(map, prefix + "EmptyVASTResponse", this.EmptyVASTResponse);
            this.SetParamSimple(map, prefix + "EmptyVMAPResponse", this.EmptyVMAPResponse);
            this.SetParamSimple(map, prefix + "Date", this.Date);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
        }
    }
}

