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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class MetaCollectTriggerConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Cycle type. Required. Valid values:</p><ul><li>ONE_TIME_CYCLE: one-time (not triggered periodically; it runs once immediately upon creation, and CrontabExpression is not specified)</li><li>HOUR_CYCLE: hourly, with CrontabExpression in the format of 0 30 * * * ?</li><li>DAY_CYCLE: daily, with CrontabExpression in the format of 0 0 2 * * ?</li><li>WEEK_CYCLE: weekly, with CrontabExpression in the format of 0 0 2 ? * MON,THU</li><li>MONTH_CYCLE: monthly, with CrontabExpression in the format of 0 0 2 1,15,L * ?</li></ul><p>Minute-level and year-level cycles are not supported. The minimum trigger interval is 1 hour.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CycleType")]
        public string CycleType{ get; set; }

        /// <summary>
        /// <p>Configuration method. Optional. Only COMMON (regular, with the cycle configured by CycleType) is supported. If not specified, COMMON is used by default.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigMode")]
        public string ConfigMode{ get; set; }

        /// <summary>
        /// <p>Cron expression (Quartz 6 fields: second minute hour day month week). Required when CycleType is not ONE_TIME_CYCLE. It must be consistent with CycleType and the details of Minute / Hour / WeekDays / MonthDays.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrontabExpression")]
        public string CrontabExpression{ get; set; }

        /// <summary>
        /// <p>Scheduling time zone (IANA time zone name). Optional, for example, Asia/Shanghai or UTC. If not specified, Asia/Shanghai is used by default.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SchedulerTimeZone")]
        public string SchedulerTimeZone{ get; set; }

        /// <summary>
        /// <p>Start time when the schedule takes effect (timestamp in milliseconds). Optional. 0 indicates no limit.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>End time when the schedule takes effect (timestamp in milliseconds). Optional. 0 indicates no limit. If not 0, it must be greater than StartTime.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>Cycle details - minute (0-59). Optional. Used for frontend display when CycleType is HOUR_CYCLE. It must be consistent with the minute field of CrontabExpression.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Minute")]
        public long? Minute{ get; set; }

        /// <summary>
        /// <p>Cycle details - hour (0-23). Optional. Used for frontend display when CycleType is DAY_CYCLE / WEEK_CYCLE / MONTH_CYCLE. It must be consistent with the hour field of CrontabExpression.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Hour")]
        public long? Hour{ get; set; }

        /// <summary>
        /// <p>Cycle details - day of week. Optional. Used for frontend display when CycleType is WEEK_CYCLE. Valid values: 1-7 (1=Monday ... 7=Sunday). It must be consistent with the week field of CrontabExpression.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WeekDays")]
        public long?[] WeekDays{ get; set; }

        /// <summary>
        /// <p>Cycle details - day of month. Optional. Used for frontend display when CycleType is MONTH_CYCLE. Valid values: 1-31. -1 indicates the end of the month (L in Cron). It must be consistent with the day field of CrontabExpression.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MonthDays")]
        public long?[] MonthDays{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CycleType", this.CycleType);
            this.SetParamSimple(map, prefix + "ConfigMode", this.ConfigMode);
            this.SetParamSimple(map, prefix + "CrontabExpression", this.CrontabExpression);
            this.SetParamSimple(map, prefix + "SchedulerTimeZone", this.SchedulerTimeZone);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "Minute", this.Minute);
            this.SetParamSimple(map, prefix + "Hour", this.Hour);
            this.SetParamArraySimple(map, prefix + "WeekDays.", this.WeekDays);
            this.SetParamArraySimple(map, prefix + "MonthDays.", this.MonthDays);
        }
    }
}

