using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using Newtonsoft.Json;

namespace SW25.GUI
{
    /// <summary>
    /// Die Map 렌더링 엔진 (Phase 2)
    ///
    /// 역할:
    /// - Die Map 파일 (JSON) 로드
    /// - 검은색 배경 + 흰색 Die 렌더링
    /// - 측정 결과(%)를 Die 위에 표시
    /// - Paint 이벤트 처리
    ///
    /// 사용 예:
    /// var renderer = new DieMapRenderer();
    /// renderer.LoadDieMap("path/to/device.dmr");
    /// renderer.UpdateDieResult("0_0_0", 95.5);  // Model 0, Group 0, Die 0 → 95.5%
    /// renderer.PaintDieMap(graphics, panel.ClientRectangle);
    /// </summary>
    public class DieMapRenderer
    {
        // ==================== 데이터 저장소 ====================
        /// <summary>
        /// 로드된 Die Map Recipe
        /// </summary>
        private VwVision_DieMap.DieMapRecipe _dieModel;

        /// <summary>
        /// Die별 측정 결과 (%)
        /// 키 형식: "ModelIndex_GroupIndex_DieIndex"
        /// </summary>
        private Dictionary<string, double> _dieResults = new Dictionary<string, double>();

        /// <summary>
        /// 캐싱된 Die 경계 상자 (절대 좌표)
        /// </summary>
        private List<VwVision_DieMap.DieBoundingBox> _cachedBoxes;

        /// <summary>
        /// Brush 캐시 (색상별)
        /// </summary>
        private Dictionary<Color, Brush> _brushCache = new Dictionary<Color, Brush>();

        /// <summary>
        /// 텍스트 렌더링용 Font
        /// </summary>
        private Font _resultFont;

        // ==================== 생성자 ====================
        public DieMapRenderer()
        {
            _cachedBoxes = new List<VwVision_DieMap.DieBoundingBox>();
            _resultFont = new Font("Arial", 9, FontStyle.Bold);
        }

        // ==================== Phase 2-A: 파일 로드 ====================
        /// <summary>
        /// Die Map JSON 파일을 로드하고 캐시를 구성합니다.
        ///
        /// 파일 형식: VwVision_DieMap.cs에서 직렬화한 JSON
        /// </summary>
        /// <param name="filePath">Die Map 파일 경로</param>
        /// <returns>성공 여부</returns>
        public bool LoadDieMap(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    System.Diagnostics.Debug.WriteLine($"[DieMapRenderer] 파일을 찾을 수 없습니다: {filePath}");
                    return false;
                }

                // JSON 파일 읽기
                string jsonContent = File.ReadAllText(filePath);

                // VwVision_DieMap.DieMapRecipe로 역직렬화
                _dieModel = JsonConvert.DeserializeObject<VwVision_DieMap.DieMapRecipe>(jsonContent);

                if (_dieModel == null)
                {
                    System.Diagnostics.Debug.WriteLine($"[DieMapRenderer] JSON 파싱 실패: {filePath}");
                    return false;
                }

                // 절대 좌표 캐시 구성
                CacheAllDieBoundingBoxes();

                System.Diagnostics.Debug.WriteLine(
                    $"[DieMapRenderer] Die Map 로드 성공: {_dieModel.Name}, " +
                    $"모델={_dieModel.Models.Count}개, " +
                    $"Die={_cachedBoxes.Count}개");

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[DieMapRenderer] 오류: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 모든 Die의 절대 좌표를 캐시합니다.
        /// 이를 통해 Paint 이벤트 시 반복 계산을 피합니다.
        /// </summary>
        private void CacheAllDieBoundingBoxes()
        {
            _cachedBoxes.Clear();

            if (_dieModel == null || _dieModel.Models == null)
                return;

            // 모든 모델의 그룹과 Die 경계 상자를 캐시
            foreach (var model in _dieModel.Models)
            {
                if (model.Groups != null)
                {
                    foreach (var group in model.Groups)
                    {
                        if (group.DieBoundingBoxes != null)
                        {
                            _cachedBoxes.AddRange(group.DieBoundingBoxes);
                        }
                    }
                }
            }
        }

        // ==================== Phase 2-B: 결과 관리 ====================
        /// <summary>
        /// Die의 측정 결과(%)를 업데이트합니다.
        /// </summary>
        /// <param name="dieKey">키 형식: "ModelIndex_GroupIndex_DieIndex"</param>
        /// <param name="resultPercent">측정 결과 (%)</param>
        public void UpdateDieResult(string dieKey, double resultPercent)
        {
            if (string.IsNullOrEmpty(dieKey))
                return;

            // Math.Clamp은 .NET 4.8 이상에서만 지원되므로 수동 구현
            double clampedValue = resultPercent < 0.0 ? 0.0 : (resultPercent > 100.0 ? 100.0 : resultPercent);
            _dieResults[dieKey] = clampedValue;
        }

        /// <summary>
        /// 특정 Die의 측정 결과를 조회합니다.
        /// </summary>
        public double GetDieResult(string dieKey)
        {
            return _dieResults.ContainsKey(dieKey) ? _dieResults[dieKey] : 0.0;
        }

        /// <summary>
        /// 모든 측정 결과를 초기화합니다.
        /// </summary>
        public void ClearAllResults()
        {
            _dieResults.Clear();
        }

        // ==================== Phase 2-C: 렌더링 (핵심) ====================
        /// <summary>
        /// Die Map을 화면에 그립니다.
        ///
        /// 렌더링 순서:
        /// 1. 검은색 배경 채우기
        /// 2. 흰색 Die 그리기 (절대 좌표 캐시 사용)
        /// 3. 측정 결과(%) 텍스트 표시 (노란색)
        /// </summary>
        /// <param name="g">Graphics 객체</param>
        /// <param name="rect">렌더링 영역</param>
        public void PaintDieMap(Graphics g, Rectangle rect)
        {
            if (g == null || _dieModel == null || _cachedBoxes.Count == 0)
            {
                // 캐시가 없으면 검은색만 표시
                g?.FillRectangle(Brushes.Black, rect);
                return;
            }

            // 안티에일리어싱 활성화
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // 1. 검은색 배경
            g.FillRectangle(Brushes.Black, rect);

            // 스케일 계산 (Die 맵이 rect 안에 맞도록)
            float baseWidth = _dieModel.BaseWidth > 0 ? _dieModel.BaseWidth : 240f;
            float baseHeight = _dieModel.BaseHeight > 0 ? _dieModel.BaseHeight : 241f;

            float scaleX = rect.Width / baseWidth;
            float scaleY = rect.Height / baseHeight;
            float scale = Math.Min(scaleX, scaleY);

            // 2. 흰색 Die 렌더링
            using (Pen whitePen = new Pen(Color.White, 1.5f))
            using (Brush whiteBrush = new SolidBrush(Color.White))
            {
                foreach (var box in _cachedBoxes)
                {
                    // 절대 좌표 (mm) → 픽셀 좌표
                    int x = rect.Left + (int)(box.left * scale);
                    int y = rect.Top + (int)(box.top * scale);
                    int width = (int)(box.Width * scale);
                    int height = (int)(box.Height * scale);

                    Rectangle dieRect = new Rectangle(x, y, width, height);

                    // 경계 검사 (rect 범위 내에만 그리기)
                    if (!rect.IntersectsWith(dieRect))
                        continue;

                    // 흰색 Die 그리기
                    g.FillRectangle(whiteBrush, dieRect);
                    g.DrawRectangle(whitePen, dieRect);

                    // 3. 결과(%) 텍스트 표시
                    string dieKey = $"{box.modelNo}_{box.groupNo}_{box.DieLayoutIndex}";
                    if (_dieResults.ContainsKey(dieKey))
                    {
                        double resultPercent = _dieResults[dieKey];
                        string resultText = $"{resultPercent:F1}%";

                        SizeF textSize = g.MeasureString(resultText, _resultFont);
                        float textX = dieRect.X + (dieRect.Width - textSize.Width) / 2;
                        float textY = dieRect.Y + (dieRect.Height - textSize.Height) / 2;

                        // 노란색 텍스트로 결과 표시
                        g.DrawString(resultText, _resultFont, Brushes.Yellow, textX, textY);
                    }
                }
            }
        }

        // ==================== 헬퍼 메서드 ====================
        /// <summary>
        /// Die Map Recipe의 이름을 가져옵니다.
        /// </summary>
        public string GetModelName()
        {
            return _dieModel?.Name ?? "Unknown";
        }

        /// <summary>
        /// 로드된 모델의 Base 크기를 가져옵니다.
        /// </summary>
        public Size GetBaseSize()
        {
            if (_dieModel == null)
                return new Size(240, 241);

            return new Size((int)_dieModel.BaseWidth, (int)_dieModel.BaseHeight);
        }

        /// <summary>
        /// 현재 로드된 Die의 총 개수를 반환합니다.
        /// </summary>
        public int GetTotalDieCount()
        {
            return _cachedBoxes.Count;
        }

        /// <summary>
        /// 리소스를 정리합니다.
        /// </summary>
        public void Dispose()
        {
            _resultFont?.Dispose();

            foreach (var brush in _brushCache.Values)
            {
                brush?.Dispose();
            }
            _brushCache.Clear();
        }
    }
}
